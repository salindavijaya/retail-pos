# Testing strategy

**Purpose:** what must be tested, how, and what evidence a pull request must show. **Status:** approved at Gate 2 (4 Dec 2026); the release acceptance criteria in section 8 are a draft until Gate 4. A business-critical feature is never "done" on unit tests alone.

## 1. Levels

| Level | What it proves | Tooling |
|---|---|---|
| Unit (domain) | Pure rules: numeric model, units, cost, pricing, allocation, return split, ledger allocation, cash arithmetic | xUnit; FsCheck property tests |
| Integration | Application services against a real temporary SQLite database: transactions, triggers, constraints, idempotency, migrations | xUnit with temporary database files |
| Reconciler | Invariants hold after every scenario | The reconciler (`DATABASE_DESIGN.md` section 5), called at the end of every integration scenario |
| Architecture | Dependency rule; no floating-point money; no direct SQL outside Infrastructure | Architecture tests and analyzers |
| Crash and power | Committed work survives; nothing half-applied | Kill-mid-transaction tests; manual hard power-off on the shop laptop |
| End to end | Business scenarios through the UI | UI automation where practical; otherwise a scripted manual protocol with evidence |
| Hardware | Printer, scanner, touchscreen, drawer, USB | Manual protocols in `HARDWARE_INTEGRATION.md` on the shop's hardware |
| Security | Authorization matrix, lockout, log redaction, tamper detection | Automated plus review |
| Backup and restore | Randomized-history round trips; restore on a second PC | Automated plus manual on real hardware |
| Long-run | No leaks or growth over 30 days | Soak run on the shop laptop |

## 2. Rules for every ticket

1. Tests are written with the code, and the ticket lists the test classes it must add.
2. Every golden vector in `DOMAIN_RULES.md` (N-1, C-1, P-1, R-1 to R-4, L-1, H-1) is an automated test with the exact numbers.
3. Money, stock, credit and cash code needs property-based tests (random histories, random discounts, random unit conversions), and each ends with the reconciler.
4. No test is deleted or weakened to make a build pass. If a test is wrong, say so on the pull request and explain.
5. Tests that were not run, or failed, are reported as such. A pull request never claims success it did not observe.
6. Bugs get a failing test first, then the fix.

## 3. Mandatory test classes

- **Numerics:** scales, rounding at each listed point only, overflow failure, conversion validity (including a 50 kg sack sold in 0.25 kg steps).
- **Costing:** receipt blending, zero and negative on-hand, return re-entry, adjustments, receipt reversal (exact and approximate cases).
- **Pricing:** line then bill discount, allocation residual, ceiling and PIN rule, below-cost warning.
- **Sale transaction:** atomicity (inject a failure at every step), idempotency, receipt number gaplessness, clock guard, negative-stock flag.
- **Returns:** receivable-first split, cash guard rejection, cumulative cap, restock and damaged lines, cancellation.
- **Credit:** allocation order, overpayment rejection, outstanding never negative, invariants, statements, ageing.
- **Cash:** expected cash, one open session, closed sessions immutable, close blocked by held drafts.
- **Triggers:** UPDATE and DELETE rejected on every immutable table.
- **Authorization:** one test per matrix row.
- **Backup:** full, incremental, chain gap, truncation, reorder, wrong key, old and new schema.
- **Migrations:** from empty and from each released fixture.

## 4. Crash and power tests

- **Automated:** start a sale transaction, kill the process at each step (a test hook), reopen, and require no partial state and a clean reconciler.
- **Manual on the shop laptop (S-4):** repeated hard power-offs (hold the power button) during activity, then restart. Pass: the database opens, the integrity check passes, and no sale that was reported saved is missing. The test is repeated at least 20 times with the battery in and with it removed if practical.

## 5. Spikes

Run first, in Sprint 0, on the shop's hardware. A spike is a throwaway tool; no spike code ships.

| Spike | Pass criteria | If it fails |
|---|---|---|
| S-1 Platform | A .NET 10 WPF window shows Sinhala text with correct conjuncts and accepts Sinhala keyboard input on Windows 10 22H2; startup time and memory recorded | WinUI 3, or the Electron fallback from Stage 1 |
| S-2 Printing | Raw ESC/POS through the spooler prints English, Sinhala raster at three sizes, a barcode and a cut; legible at a usable size; a 40-line receipt in about 10 seconds or less (provisional) | Driver-printing mode becomes primary, or the R-03 fallback receipt |
| S-3 Numerics | Scaled-integer round trip with decimal calculation; no unexplained rounding difference over many random cases and awkward factors | Adjust the scales before any schema is built |
| S-4 Durability | WAL plus synchronous=FULL; repeated process kills and hard power-offs; database opens, integrity passes, no acknowledged sale lost | Strong power-loss guidance; UPS becomes a condition of sale |
| S-5 Backup and restore | Snapshot while writing, encrypt, restore on a second PC from the recovery sheet within 15 minutes on the A-06 dataset; the owner can follow the sheet unaided | Fall back to full-only backups with a longer loss window |
| S-6 Scanner | Detection works with the shop scanner including prefix and suffix; wrong-field protection; a printed label scans | Change thresholds, or HID POS mode |
| S-7 Installer | Build, install, upgrade, uninstall with data preserved on Windows 10; SmartScreen behaviour noted | Inno Setup or MSIX |
| S-8 Label PDF | Sinhala names shape correctly in the PDF; barcodes scan from the printed sheet | Another PDF route |

## 6. Business acceptance scenarios

Each must pass on the shop laptop with real hardware before release.

1. Sell a mixed grocery and construction-material order.
2. Sell rice in kilograms from sack-based inventory.
3. Scan a manufacturer barcode.
4. Sell a product using a shop-generated barcode.
5. Receive stock at a changed purchase cost.
6. Recalculate weighted-average cost.
7. Make a cash sale with discounts.
8. Make a credit sale.
9. Make a mixed cash-credit sale.
10. Accept multiple partial credit repayments.
11. Cancel a completed sale.
12. Return some items from an invoice (including a discounted mixed invoice).
13. Reconcile daily cash.
14. Recover from an unexpected restart.
15. Restore a backup on a second PC from the recovery sheet.
16. Install an approved update.
17. Recover from a failed migration.

## 7. Evidence in every pull request

A test summary listing what ran and the result; the commands used; any test that was skipped, with the reason; the reconciler result for integration scenarios; screenshots or hardware notes where the ticket requires them; and an honest list of known gaps.

## 8. Release acceptance criteria

The measurable criteria are in `docs/RELEASE_READINESS.md` (approved at Gate 4). The summary below is kept for orientation only; if they differ, `docs/RELEASE_READINESS.md` wins.

- No unresolved critical or high-severity defect.
- All business acceptance scenarios pass on the shop laptop.
- A backup is restored on a second PC from the recovery sheet within the target (mandatory).
- Reconciler clean on the shop's real data and on randomized histories.
- Sinhala receipt legible on the shop printer (S-2).
- 30-day soak run with no unbounded growth.
- Authorization matrix tests all pass; no secrets in logs or diagnostics.
- Migration tests pass from every released fixture; a failed migration recovers automatically.
