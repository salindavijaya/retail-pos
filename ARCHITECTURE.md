# Architecture

**Purpose:** the structure of the application, its components and the rules that keep it maintainable. **Status:** approved at Gate 1 (2 Dec 2026) and Gate 2 (4 Dec 2026). Changing anything here needs a proposed ADR and the owner's approval (`DEVELOPMENT_WORKFLOW.md`).

## 1. Shape

One Windows desktop process on .NET 10 (LTS) with WPF. In R1 it has no Windows service, opens no network port and makes no outbound network call.

```mermaid
flowchart TB
  UI["Pos.UI: WPF screens (thin)"] --> APP
  WK["Background workers: backup, checks, print queue, USB watch"] --> APP
  APP["Pos.Application: one use case = one transaction"] --> DOM["Pos.Domain: pure rules, no I/O"]
  APP -->|interfaces owned by Application| ADP
  subgraph ADP["Adapters"]
    SQL["Pos.Infrastructure.Sqlite"]
    PRN["Pos.Infrastructure.Printing"]
    HW["Pos.Infrastructure.Hardware"]
    BKP["Pos.Infrastructure.Backup"]
  end
```

- **Process model:** one instance, enforced by a named mutex. The process hosts screens, application services, domain rules, adapters and background workers. Only the main connection writes business data; each worker has its own connection.
- **Dependency rule:** UI depends on Application, Application on Domain, and Infrastructure implements interfaces owned by Application. Nothing depends on the UI. An architecture test fails the build if this is broken.
- **Explicit SQL, no ORM change tracking.** A thin mapper is allowed.
- **Cross-cutting services:** a clock abstraction (UTC in, local time out), structured logging with redaction, string resources for localization, the authorization service, the audit writer and the unit of work.

## 2. Solution layout

```
src/
  Pos.Domain/                    pure rules: money, quantity, units, cost, pricing, allocation
  Pos.Application/               use cases and the interfaces they need
  Pos.Infrastructure.Sqlite/     repositories, migrations, reconciler
  Pos.Infrastructure.Printing/   receipt renderer, ESC/POS, print queue
  Pos.Infrastructure.Backup/     snapshot, package, replicate, prune, restore
  Pos.Infrastructure.Hardware/   scanner input, USB watcher
  Pos.UI/                        WPF, MVVM, resources (English, Sinhala)
tests/
  Pos.Domain.Tests/  Pos.Integration.Tests/  Pos.Reconciler.Tests/  Pos.Architecture.Tests/
```

Candidate libraries (not locked; versions are fixed by the Sprint 0 tickets): Microsoft.Data.Sqlite, CommunityToolkit.Mvvm, Serilog, xUnit, FsCheck, Velopack, an Argon2id library, and a PDF library chosen by spike S-8.

## 3. Components

| Component | Responsibility | Owns tables | Key interfaces |
|---|---|---|---|
| Catalogue | Products, items, units, barcodes, price history | products, sellable_items, item_units, barcodes, price_history, units, categories | ICatalogueService, IBarcodeResolver |
| Inventory | Movements, stock cache, weighted-average cost | stock_movements, stock_levels | IInventoryService, ICostCalculator |
| Pricing | Line and bill totals, discount allocation, rounding | none (pure domain) | IPricingEngine |
| Sales | Cart, held sales, sale completion | sales, sale_lines, drafts | ISaleService.Complete |
| Returns | Returns, cancellations, receivable-first split | returns, return_lines | IReturnService |
| Credit | Ledger, repayments, allocation, statements | customers, customer_ledger, repayments | ICreditService |
| Cash | Sessions, cash entries, reconciliation | cash_sessions, cash_entries | ICashService |
| Receiving | Suppliers, receipts, reversals | suppliers, receipts, receipt_lines | IReceivingService |
| Reporting | Reports and exports | none (reads) | IReportService |
| Import | Templates, validation, commit | import_batches | IImportService |
| Security and audit | Credentials, lockout, authorization, audit writer | owner_credentials, operator_credentials, audit_log, clock_state | IAuthorizationService.Require, IAuditWriter |
| Backup | Snapshot, package, replicate, prune, restore | backup_destinations, backup_history | IBackupService, IBackupDestination |
| Hardware | Printing, scanner input, drawer, USB arrival | print_jobs | IReceiptPrinter, IReceiptRenderer, IScannerInput |
| Settings and diagnostics | Settings, logs, integrity checks, reconciler | settings, counters, schema_migrations | ISettings, IReconciler |

Every application service runs one use case in one transaction through `IUnitOfWork` and calls `IAuthorizationService.Require(action)` before changing anything that `SECURITY.md` marks as owner-authorized.

## 4. Startup and shutdown

1. Single-instance check. 2. Read the bootstrap file (data folder location). 3. Open the database with WAL, synchronous=FULL and foreign keys on. 4. Quick integrity check; on failure show the recovery screen offering the latest verified backup. 5. Take a verified backup, then run pending migrations. 6. Clock guard. 7. Offer to restore an autosaved cart. 8. Start workers. 9. Show login.

Shutdown: stop workers, finish the print queue or mark jobs unknown, checkpoint the WAL, close the database. An abrupt shutdown recovers through steps 3 and 4 on the next start.

## 5. Screens

| Screen | Purpose | Notable rules |
|---|---|---|
| Login | Operator sign-in; counter-user pick if enabled | Idle lock optional |
| Checkout | Build and complete a sale | Home screen; scan, search, tiles |
| Payment dialog | Cash, credit or mixed | Keypad, quick-cash buttons, change shown large |
| Customer picker | Find or quick-register a customer | Name and phone for credit |
| Held sales | List and resume carts | Blocks session close while any remain |
| Sales history | Search, reprint, start a return | Return needs owner PIN |
| Return or cancellation | Select lines, review the receivable-first split | Owner PIN and reason |
| Customers and credit | Balances, repayment, statement, ageing | Overpayment rejected |
| Cash | Open and close a session, cash-in or cash-out, summary | Close shows shortage or excess |
| Stock receiving, Stock correction | Receipts, voids, corrections | Owner PIN |
| Catalogue | Products, items, units, barcodes, prices, label PDFs | Price, cost, new items need PIN |
| Reports, Import | Reports and export; template import | Cost and profit reports and import need PIN |
| Backup and restore, Settings | Status, destinations, restore; shop and hardware settings | Restore and settings need PIN |
| Hardware tests, Diagnostics, About | Test tools, integrity check, logs, versions | Diagnostics export masks personal data |

**Checkout layout:** search or scan bar, category tiles and item tiles on the left; customer chip, cart lines, totals and the highlighted Pay button on the right; an action strip (Hold, Recall, Discount, Reprint, Lock) under the tiles. Shortcuts: F2 search, F3 customer, F4 hold, F5 recall, F6 line discount, F7 bill discount, F8 pay, Delete remove line, plus and minus quantity, asterisk type a quantity, Esc close dialog, Ctrl+R reprint last receipt, Ctrl+L lock.

**Payment dialog:** large payable total; Cash, Credit and Mixed. Cash has an on-screen keypad and quick buttons (Exact, 1,000, 2,000, 5,000, editable). Change is shown large. Complete stays disabled until tendered is at least the cash portion and is disabled on press to prevent a double submit. Credit requires a customer. Mixed shows credit as the remainder.

**Interface language:** all strings from resource files in English and Sinhala with a bundled Sinhala font; dates day/month/year, Western digits, money as "Rs. 1,234.50". Every message states what happened, what the app did, and what the operator can do next.

## 6. Architecture decisions

Summarized here; full records are in `DECISIONS.md`.

- **ADR-001** Native Windows desktop on .NET 10 LTS with WPF, not Electron, Tauri or a local web app.
- **ADR-002** SQLite with WAL and synchronous=FULL; scaled-integer storage; triggers and constraints.
- **ADR-003** No live-database encryption in R1; disk encryption recommended; encrypted backups.
- **ADR-004** Backups: verified snapshot, envelope encryption to a public key, full plus incremental, created once and replicated.
- **ADR-005** Raw ESC/POS through the Windows spooler with Sinhala as raster; driver printing as fallback.
- **ADR-006/007** Keyboard-wedge scanner detection; bundled Sinhala font; shaping-capable PDF library.
- **ADR-008** Self-contained install; Velopack; unsigned R1 installed in person; purchased certificate for R2.
- **ADR-009** R1 off-site backup via a synced folder; native Google upload in R2.
- **ADR-010** Layers, atomic sale, invariant checker, tax seam, no distributed components.
