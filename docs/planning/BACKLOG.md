# Backlog

**Purpose:** the complete R1 ticket list in dependency order, by sprint. Tickets marked **detailed** have a full 18-part ticket in `tickets/`; the rest are refined one sprint ahead using the implementation-ticket template, then created as issues. **Status:** draft for Gate 3. Sizes: S about a day of work plus review, M two to three days, L four to five days.

## Epics

- **E0** Foundations and spikes
- **E1** Domain core
- **E2** Persistence foundation
- **E3** Catalogue and barcodes
- **E4** Inventory and receiving
- **E5** Sales and checkout
- **E6** Receipts and hardware
- **E7** Returns and cancellations
- **E8** Customers and credit
- **E9** Cash sessions
- **E10** Security, authorization and audit
- **E11** Backup and recovery
- **E12** Import and go-live data
- **E13** Reports and export
- **E14** Operations, installer and updates
- **E15** Hardening and release

## Milestones

- **M0 Foundations and spikes**
- **M1 Domain and data foundation**
- **M2 Business engine**
- **M3 Counter ready**
- **M4 Safety net**
- **M5 Reports and operations**
- **M6 Hardening and go-live**

## Sprint 0: Foundations and spikes (M0 Foundations and spikes)

**Exit criteria:** Repository, CI and rules in place; all hardware and numeric spikes reported; design documents updated with the results.

| Ticket | Title | Epic | Depends on | Size | Requirements | Detail |
|---|---|---|---|---|---|---|
| T-001 | Solution skeleton and build settings | E0 | none | S | NFR-MNT-01 | detailed |
| T-002 | CI workflow: build, test, format | E0 | T-001 | S | NFR-MNT-01 | detailed |
| T-003 | Architecture tests and banned-API rules | E0 | T-001 | M | INV-14, FR-INV-08, NFR-AVL-01 | detailed |
| T-004 | Spike S-1: WPF, Sinhala UI and laptop facts | E0 | T-001 | M | FR-INS-05, NFR-USE-01, NFR-COMP-01 | detailed |
| T-005 | Spike S-2: raw ESC/POS and Sinhala raster printing | E0 | T-001 | L | FR-RCP-08, FR-HW-02 | detailed |
| T-006 | Spike S-3: numerics and scaled-integer round trip | E0 | T-001 | M | FR-INV-08, INV-14 | detailed |
| T-007 | Spike S-4: SQLite durability harness | E0 | T-001 | M | NFR-DUR-01 | detailed |
| T-008 | Spike S-6: scanner burst detection | E0 | T-001 | S | FR-HW-01 | detailed |
| T-009 | Spike S-8: label PDF with Sinhala and barcodes | E0 | T-001 | M | FR-BAR-03, FR-BAR-04 | detailed |
| T-010 | Spike S-7: installer build, upgrade and uninstall | E0 | T-004 | M | FR-INS-01, FR-INS-02 | detailed |
| T-011 | Spike S-5: backup snapshot, encryption and restore prototype | E0 | T-006 | L | FR-BKP-03, FR-BKP-11 | detailed |
| T-012 | Apply spike outcomes to the design documents | E0 | T-004, T-005, T-006, T-007, T-008, T-009, T-010, T-011 | S | DECISIONS | detailed |

## Sprint 1: Domain core (M1 Domain and data foundation)

**Exit criteria:** Every pure rule (numbers, units, cost, pricing, returns, credit, cash) implemented with its golden vectors and property tests.

| Ticket | Title | Epic | Depends on | Size | Requirements | Detail |
|---|---|---|---|---|---|---|
| T-020 | Money, quantity and cost types with central rounding | E1 | T-001, T-003, T-012 | M | FR-INV-08, INV-14 | detailed |
| T-021 | Unit conversion and decimals rules | E1 | T-020 | S | FR-CAT-03, FR-CAT-04 | detailed |
| T-022 | Weighted-average cost calculator | E1 | T-020, T-021 | M | FR-INV-03, FR-INV-04, FR-PUR-03 | detailed |
| T-023 | Pricing engine: discounts, allocation, rounding line | E1 | T-020, T-021 | M | FR-PRC-03 to FR-PRC-08 | detailed |
| T-024 | Return value and receivable-first split calculator | E1 | T-020 | M | FR-RET-02, FR-RET-05, FR-RET-06 | detailed |
| T-025 | Credit allocation calculator | E1 | T-020 | M | FR-CUS-04, FR-CUS-05 | detailed |
| T-026 | Cash expected-closing calculator and session rules | E1 | T-020 | S | FR-CSH-03, FR-CSH-06 | detailed |

## Sprint 2: Persistence foundation (M1 Domain and data foundation)

**Exit criteria:** Schema, triggers, migrations, unit of work, counters, clock and the reconciler exist and are tested.

| Ticket | Title | Epic | Depends on | Size | Requirements | Detail |
|---|---|---|---|---|---|---|
| T-030 | Connection factory, unit of work, data folder and single instance | E2 | T-001, T-012 | M | FR-SEC-09, FR-INS-02, NFR-DUR-01 | refine before sprint |
| T-031 | Migration framework | E2 | T-030 | M | FR-UPD-03 | refine before sprint |
| T-032 | Migration: reference and catalogue tables | E2 | T-031, T-012 | M | FR-CAT-01 to FR-CAT-05 | refine before sprint |
| T-033 | Migration: stock and receiving tables | E2 | T-032 | M | FR-INV-01, FR-PUR-02 | refine before sprint |
| T-034 | Migration: customers, credit ledger, cash sessions and entries | E2 | T-033 | M | FR-CUS-03, FR-CUS-04, FR-CSH-02 | refine before sprint |
| T-035 | Migration: sales, returns, repayments and drafts (with tax seam) | E2 | T-034 | L | FR-SAL-08, FR-TAX-01 | refine before sprint |
| T-036 | Migration: audit, credentials, clock, backup, print, import, outbox | E2 | T-031 | M | FR-SEC-06, FR-SEC-07 | refine before sprint |
| T-037 | Reconciler and scenario test harness | E2 | T-035, T-036 | L | FR-DIA-03, INV-03 to INV-10 | refine before sprint |
| T-038 | Counters, sequence, idempotency and clock | E2 | T-031 | M | INV-10, INV-13, INV-15 | refine before sprint |

## Sprint 3: Security core, catalogue and barcodes (M2 Business engine)

**Exit criteria:** Audit, PIN, authorization matrix, clock guard, catalogue and barcode services tested.

| Ticket | Title | Epic | Depends on | Size | Requirements | Detail |
|---|---|---|---|---|---|---|
| T-040 | Audit writer and event types | E10 | T-036, T-038 | M | FR-SEC-06 | refine before sprint |
| T-041 | Credential service: Argon2id hashing and persistent lockout | E10 | T-036, T-038 | M | FR-SEC-02, FR-SEC-04 | refine before sprint |
| T-042 | Authorization service and matrix tests | E10 | T-040, T-041 | M | FR-SEC-03 | refine before sprint |
| T-043 | Operator login, idle lock and counter user | E10 | T-041 | S | FR-SEC-01, FR-SEC-05 | refine before sprint |
| T-044 | Clock guard service | E10 | T-038, T-040 | S | FR-CSH-10 | refine before sprint |
| T-050 | Catalogue service | E3 | T-032, T-042, T-021 | L | FR-CAT-01 to FR-CAT-09, FR-PRC-01 | refine before sprint |
| T-051 | Barcode service: mapping, resolver, generation | E3 | T-050 | M | FR-BAR-01 to FR-BAR-03, FR-CAT-10 | refine before sprint |

## Sprint 4: Inventory, receiving, cash and customers (M2 Business engine)

**Exit criteria:** Stock, costing, receiving, corrections, cash sessions and customers work end to end at service level.

| Ticket | Title | Epic | Depends on | Size | Requirements | Detail |
|---|---|---|---|---|---|---|
| T-052 | Inventory service: movements, stock levels, costing | E4 | T-033, T-022, T-040 | L | FR-INV-01 to FR-INV-07 | refine before sprint |
| T-053 | Receiving service with void and re-enter | E4 | T-052, T-042 | M | FR-PUR-01 to FR-PUR-06 | refine before sprint |
| T-054 | Manual stock correction and adjustment history | E4 | T-052, T-042 | S | FR-INV-05, FR-INV-06 | refine before sprint |
| T-055 | Supplier management | E4 | T-033, T-040 | S | FR-PUR-04 | refine before sprint |
| T-060 | Cash session service: sessions, cash-in, cash-out | E9 | T-034, T-026, T-042, T-044 | M | FR-CSH-01 to FR-CSH-07, FR-CSH-09 | refine before sprint |
| T-061 | Customer service | E8 | T-034, T-040 | S | FR-CUS-01, FR-CUS-02, FR-CUS-10 | refine before sprint |

## Sprint 5: Sales engine and UI shell (M2 Business engine)

**Exit criteria:** A sale completes atomically with all effects; scenarios 1 to 9 pass; the UI shell exists.

| Ticket | Title | Epic | Depends on | Size | Requirements | Detail |
|---|---|---|---|---|---|---|
| T-062 | Sale completion service | E5 | T-023, T-052, T-060, T-061, T-038, T-037 | L | FR-SAL-03, FR-SAL-08 to FR-SAL-13 | refine before sprint |
| T-063 | Held sales and cart autosave | E5 | T-035 | S | FR-SAL-05, FR-SAL-06, FR-SAL-07 | refine before sprint |
| T-064 | Sales search and receipt data model | E5 | T-062 | M | FR-SAL-11, FR-RCP-01, FR-RCP-04 | refine before sprint |
| T-065 | Sales scenario suite (scenarios 1 to 9) | E5 | T-062, T-051 | M | TESTING_STRATEGY scenarios 1 to 9 | refine before sprint |
| T-066 | Development data seeder with synthetic shop data at A-06 scale | E5 | T-050, T-052, T-061 | S | NFR-DATA-01, NFR-PERF-01 | refine before sprint |
| T-080 | UI shell, localization, PIN dialog and message patterns | E5 | T-004, T-042 | L | FR-INS-05, NFR-USE-01, FR-SEC-03 | refine before sprint |

## Sprint 6: Returns, credit and printing core (M2 Business engine)

**Exit criteria:** Returns, repayments and opening balances pass scenarios 10 to 13; the receipt renderer and printer adapter print on the shop printer.

| Ticket | Title | Epic | Depends on | Size | Requirements | Detail |
|---|---|---|---|---|---|---|
| T-070 | Return and cancellation service | E7 | T-024, T-062 | L | FR-RET-01 to FR-RET-11 | refine before sprint |
| T-071 | Credit service: repayments, adjustments, statements data | E8 | T-025, T-062 | L | FR-CUS-03 to FR-CUS-08 | refine before sprint |
| T-072 | Opening-balance invoices | E8 | T-071 | S | FR-CUS-09 | refine before sprint |
| T-073 | Returns, credit and cash scenario suite (scenarios 10 to 13) | E7 | T-070, T-071, T-072 | M | TESTING_STRATEGY scenarios 10 to 13 | refine before sprint |
| T-090 | Receipt renderer | E6 | T-005, T-064 | L | FR-RCP-01, FR-RCP-03, FR-RCP-08 | refine before sprint |
| T-091 | Printer adapter and print queue | E6 | T-005, T-090 | L | FR-SAL-10, FR-HW-02 | refine before sprint |

## Sprint 7: Checkout UI, receipts and scanner (M3 Counter ready)

**Exit criteria:** A cashier can scan, sell, pay, hold, recall and reprint on the shop laptop with real hardware.

| Ticket | Title | Epic | Depends on | Size | Requirements | Detail |
|---|---|---|---|---|---|---|
| T-092 | Receipt types and templates | E6 | T-090, T-070, T-071 | M | FR-RCP-02, FR-RCP-04 to FR-RCP-07, FR-RET-09 | refine before sprint |
| T-093 | Scanner input adapter | E6 | T-008, T-080 | S | FR-HW-01, FR-BAR-02 | refine before sprint |
| T-082 | Checkout screen | E5 | T-066, T-080, T-093, T-051, T-062 | L | FR-SAL-01, FR-SAL-02, FR-CAT-07 | refine before sprint |
| T-083 | Payment dialog and completion flow | E5 | T-082, T-091 | L | FR-SAL-03, FR-SAL-04, FR-PRC-04 | refine before sprint |
| T-084 | Held sales, recall, reprint and sales history screens | E5 | T-063, T-064, T-083 | M | FR-SAL-05, FR-SAL-11, FR-RCP-04 | refine before sprint |
| T-094 | Cash drawer pulse | E6 | T-091 | S | FR-HW-04 | refine before sprint |
| T-095 | Hardware test screen | E6 | T-091, T-093 | M | FR-HW-03 | refine before sprint |

## Sprint 8: Back-office screens (M3 Counter ready)

**Exit criteria:** Returns, credit, cash, catalogue, receiving, corrections and settings are usable.

| Ticket | Title | Epic | Depends on | Size | Requirements | Detail |
|---|---|---|---|---|---|---|
| T-085 | Return and cancellation screens | E7 | T-070, T-080 | M | FR-RET-01 to FR-RET-04 | refine before sprint |
| T-086 | Customers and credit screens | E8 | T-071, T-080 | L | FR-CUS-05 to FR-CUS-08 | refine before sprint |
| T-087 | Cash screens | E9 | T-060, T-080 | M | FR-CSH-01 to FR-CSH-08 | refine before sprint |
| T-088 | Catalogue screens | E3 | T-050, T-051, T-080 | L | FR-CAT-01 to FR-CAT-10 | refine before sprint |
| T-089 | Receiving and stock correction screens | E4 | T-053, T-054, T-055, T-080 | M | FR-PUR-01 to FR-PUR-06, FR-INV-05 | refine before sprint |
| T-130 | Settings service and screen | E14 | T-042, T-080 | M | FR-INS-04, FR-PRC-04 | refine before sprint |

## Sprint 9: Backup engine (M4 Safety net)

**Exit criteria:** Full and incremental backups, replication, pruning and restore work and verify.

| Ticket | Title | Epic | Depends on | Size | Requirements | Detail |
|---|---|---|---|---|---|---|
| T-100 | Backup package format and crypto | E11 | T-011, T-012 | L | FR-BKP-01, FR-BKP-03 | refine before sprint |
| T-101 | Full snapshot backup and verification | E11 | T-100, T-037 | M | FR-BKP-04, FR-BKP-05 | refine before sprint |
| T-102 | Incremental backup and chain | E11 | T-101 | L | FR-BKP-04, FR-BKP-05 | refine before sprint |
| T-103 | Destinations, replication and USB watcher | E11 | T-101 | L | FR-BKP-01, FR-BKP-08 | refine before sprint |
| T-104 | Retention pruner with safeguards | E11 | T-102, T-103 | M | FR-BKP-06, FR-BKP-12 | refine before sprint |
| T-105 | Restore engine | E11 | T-102, T-031 | L | FR-BKP-09, FR-BKP-10 | refine before sprint |

## Sprint 10: Backup operations and import (M4 Safety net)

**Exit criteria:** Scheduler, alerts, recovery sheet and restore wizard; catalogue, stock, customer and balance import.

| Ticket | Title | Epic | Depends on | Size | Requirements | Detail |
|---|---|---|---|---|---|---|
| T-106 | Backup scheduler, status and alerts | E11 | T-103, T-104 | M | FR-BKP-04, FR-BKP-07 | refine before sprint |
| T-107 | Backup, restore and recovery-sheet screens | E11 | T-105, T-106, T-080 | L | FR-BKP-03, FR-BKP-09 | refine before sprint |
| T-108 | Backup randomized-history test suite | E11 | T-105 | M | FR-BKP-05, FR-BKP-09 | refine before sprint |
| T-110 | Import framework: templates, validation, preview, errors | E12 | T-037 | L | FR-IMP-01 to FR-IMP-03, FR-IMP-05, FR-IMP-06 | refine before sprint |
| T-111 | Catalogue and opening-stock import | E12 | T-110, T-050, T-052 | M | FR-IMP-04 | refine before sprint |
| T-112 | Customer and opening-balance import | E12 | T-110, T-072 | M | FR-IMP-07, FR-CUS-09 | refine before sprint |

## Sprint 11: Reports and labels (M5 Reports and operations)

**Exit criteria:** All required reports, exports, statements and barcode label PDFs.

| Ticket | Title | Epic | Depends on | Size | Requirements | Detail |
|---|---|---|---|---|---|---|
| T-113 | Catalogue CSV export | E12 | T-050 | S | FR-IMP-08 | refine before sprint |
| T-120 | Report framework and export formats | E13 | T-037, T-080 | L | FR-RPT-02, FR-RPT-04 | refine before sprint |
| T-121 | Sales reports | E13 | T-120, T-064 | M | FR-RPT-01 | refine before sprint |
| T-122 | Inventory and purchasing reports | E13 | T-120, T-053 | M | FR-RPT-01, FR-RPT-03 | refine before sprint |
| T-123 | Profit estimate report | E13 | T-121 | S | FR-RPT-05, FR-RPT-03 | refine before sprint |
| T-124 | Customer credit reports and statements | E13 | T-120, T-071 | M | FR-CUS-07, FR-CUS-08 | refine before sprint |
| T-125 | Cash reconciliation report and session summary | E13 | T-120, T-060, T-092 | M | FR-CSH-08, FR-RPT-01 | refine before sprint |
| T-126 | Barcode label PDF with fixed presets | E3 | T-009, T-051 | M | FR-BAR-04, FR-BAR-06 | refine before sprint |

## Sprint 12: Operations (M5 Reports and operations)

**Exit criteria:** First-run wizard, diagnostics, installer, update preparation and rollback, licence seam.

| Ticket | Title | Epic | Depends on | Size | Requirements | Detail |
|---|---|---|---|---|---|---|
| T-131 | First-run wizard | E14 | T-107, T-091, T-093, T-130 | L | FR-INS-03, FR-BKP-03 | refine before sprint |
| T-132 | Diagnostics and logging | E14 | T-037, T-080 | M | FR-DIA-01 to FR-DIA-04 | refine before sprint |
| T-133 | Installer packaging and data folder | E14 | T-010, T-131 | L | FR-INS-01, FR-INS-02, FR-INS-09 | refine before sprint |
| T-134 | Update preparation, migration safety and rollback | E14 | T-133, T-101, T-031 | M | FR-UPD-01 to FR-UPD-05 | refine before sprint |
| T-135 | Licence seam and About screen | E14 | T-133 | S | FR-INS-06, FR-UPD-05 | refine before sprint |

## Sprint 13: Hardening and release (M6 Hardening and go-live)

**Exit criteria:** Acceptance, crash, performance, soak and security campaigns; go-live data load; release candidate.

| Ticket | Title | Epic | Depends on | Size | Requirements | Detail |
|---|---|---|---|---|---|---|
| T-140 | Business acceptance campaign on the shop laptop | E15 | T-092, T-107, T-124, T-125 | L | TESTING_STRATEGY section 6 | refine before sprint |
| T-141 | Crash and power-off campaign | E15 | T-007, T-062 | M | NFR-DUR-01, NFR-REL-01 | refine before sprint |
| T-142 | Performance measurement against NFR targets | E15 | T-082, T-120 | M | NFR-PERF-01, NFR-REC-01 | refine before sprint |
| T-143 | 30-day soak run | E15 | T-141 | L | NFR-REL-01 | refine before sprint |
| T-144 | Security review and redaction scan | E15 | T-042, T-132 | M | NFR-SEC-01, FR-SEC-07 | refine before sprint |
| T-145 | Owner quick-start and deployment documentation (English and Sinhala) | E15 | T-131 | M | DEPLOYMENT_GUIDE | refine before sprint |
| T-146 | Go-live data load and pilot | E15 | T-111, T-112, T-107 | L | REQUIREMENTS WF-12 | refine before sprint |
| T-147 | Release candidate and release checklist | E15 | T-140, T-143, T-144, T-146 | M | RELEASE_CHECKLIST | refine before sprint |

## R2 backlog (parked, not scheduled)

| ID | Item | Source |
|---|---|---|
| R2-01 | Native Google Drive upload | FR-BKP-02 |
| R2-02 | Automatic update check, download and signed install | FR-UPD-07, FR-UPD-08 |
| R2-03 | Configurable label layouts with alignment test page | FR-BAR-05 |
| R2-04 | Signed licence file with transfer path | FR-INS-07 |
| R2-05 | Purchase and use a code-signing certificate | FR-UPD-08 |
| R2-06 | Receipt logo | FR-RCP-07 |
| R2-07 | Customer merge | FR-CUS-10 |
| R2-08 | Tax and fiscal compliance module (blocked by the IRD secured-POS specification) | FR-TAX-02, OPEN-07 |
| R2-09 | Sinhala user manual and owner training | R-16 |
| R2-10 | Remote support tooling | R-16 |
