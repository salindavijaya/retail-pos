# Requirements traceability

**Purpose:** links each part of the original brief to requirement IDs, design documents, planned tests and (from Stage 4) tickets, so nothing is built without a requirement and no requirement is left untested. **Status:** brief-to-requirement and design columns complete at Gate 2; test and ticket columns are filled in as the backlog is created and as pull requests merge. Every pull request updates the rows it touches.

Requirements without a brief source are marked [ADD] in the approved baseline and traced to an approved decision (D-xx) or amendment (AM-xx).

| Brief | Topic | Requirement IDs | Design and rules | Planned tests | Tickets |
|---|---|---|---|---|---|
| 2.1 | Environment, offline, platforms | FR-INS-08, FR-HW-01 to 06, NFR-AVL-01, NFR-COMP-01 | ARCHITECTURE, DEPLOYMENT_GUIDE | Platform spike S-1; offline run test | T-001, T-004, T-133 |
| 2.2 | Languages and Sinhala | FR-INS-05, FR-RCP-03, FR-RCP-08, FR-HW-05, NFR-USE-01, NFR-L10N-01 | ARCHITECTURE section 5, HARDWARE_INTEGRATION | S-1 (shop-laptop evidence pending), S-2, string review | T-004, T-005, T-080, T-090 |
| 2.3 | Product catalogue | FR-CAT-01 to 10, FR-BAR-01 | DOMAIN_RULES SPEC-U, DATABASE_DESIGN | Catalogue and unit tests | T-021, T-032, T-050, T-051 |
| 2.4 | Inventory and costing | FR-INV-01 to 09, FR-IMP-04 | DOMAIN_RULES SPEC-N, SPEC-C | Vectors N-1, C-1; property tests; S-3 | T-020 to T-022, T-052 to T-054 |
| 2.5 | Barcodes and labels | FR-BAR-02 to 06 | DOMAIN_RULES SPEC-U, HARDWARE_INTEGRATION | S-6, S-8 | T-009, T-051, T-126 |
| 2.6 | Pricing and discounts | FR-PRC-01 to 08, FR-CAT-08 | DOMAIN_RULES SPEC-P | Vector P-1; authorization tests | T-023, T-050, T-062 |
| 2.7 | Purchasing | FR-PUR-01 to 07 | DOMAIN_RULES SPEC-C | Costing tests, reversal tests | T-053, T-055 |
| 2.8 | Sales and checkout | FR-SAL-01 to 13 | DOMAIN_RULES SPEC-S, ARCHITECTURE section 5 | Atomicity, idempotency, scenarios 1 to 9 | T-062 to T-065, T-082 to T-084 |
| 2.9 | Customers and credit | FR-CUS-01 to 10 | DOMAIN_RULES SPEC-L | Vector L-1; invariant tests; scenario 10 | T-025, T-061, T-071, T-072, T-086 |
| 2.10 | Cash management | FR-CSH-01 to 10 | DOMAIN_RULES SPEC-H | Vector H-1; scenario 13 | T-026, T-060, T-087 |
| 2.11 | Cancellations, refunds, returns | FR-RET-01 to 11 | DOMAIN_RULES SPEC-R | Vectors R-1 to R-4; scenarios 11, 12 | T-024, T-070, T-085 |
| 2.12 | Receipts | FR-RCP-01 to 08 | HARDWARE_INTEGRATION, DOMAIN_RULES SPEC-S | S-2; receipt content tests | T-090 to T-092 |
| 2.13 | Reports and export | FR-RPT-01 to 05, FR-IMP-08 | DATABASE_DESIGN section 5 | Report-to-ledger reconciliation tests | T-113, T-120 to T-125 |
| 2.14 | Hardware | FR-HW-01 to 06 | HARDWARE_INTEGRATION | S-2, S-6; hardware protocols | T-005, T-008, T-093 to T-095 |
| 2.15 | Offline, backup, recovery | FR-BKP-01 to 12, FR-INS-09, NFR-DUR-01, NFR-DUR-02, NFR-REC-01 | BACKUP_AND_RECOVERY | S-4, S-5; randomized-history backup tests; scenarios 14, 15 | T-007, T-011, T-100 to T-108 |
| 2.16 | Updates | FR-UPD-01 to 08 | DEPLOYMENT_GUIDE, BACKUP_AND_RECOVERY section 9 | S-7; migration tests; scenarios 16, 17 | T-010, T-031, T-134 |
| 2.17 | Security and authorization | FR-SEC-01 to 10, FR-PRC-04, FR-RET-04 | SECURITY | Matrix tests, lockout, redaction scan | T-040 to T-044 |
| 2.18 | Installation and import | FR-INS-01 to 03, FR-IMP-01 to 07 | DEPLOYMENT_GUIDE, DATABASE_DESIGN section 4 | S-7; import tests | T-110 to T-112, T-131, T-133 |
| 2.19 | Diagnostics | FR-DIA-01 to 04, FR-UPD-05 | SECURITY, DATABASE_DESIGN section 5 | Integrity and reconciler tests; bundle masking test | T-037, T-132 |
| 2.20 | Commercial customization | FR-INS-04, FR-INS-05, FR-RCP-07, FR-CAT-06 | ARCHITECTURE | Settings tests | T-130 |
| SRS | Automated build, test and format checks | NFR-MNT-01 | DEVELOPMENT_WORKFLOW section 7, CODING_STANDARDS section 9, TESTING_STRATEGY section 7 | CI `build-test`; deliberate failing-test run (pending GitHub run) | T-003 |
| SRS, DOMAIN_RULES | Architecture safeguards | NFR-AVL-01, INV-02, INV-14 | ARCHITECTURE section 1, DATABASE_DESIGN section 3, CODING_STANDARDS sections 2 to 5 | Dependency tests, banned-API analyzer, SQLite package scan, posted-table SQL scan | T-004 |
| 2.21 | Exclusions | REQUIREMENTS section 2 | DECISIONS | n/a (guarded by review) | n/a |
| D-18, AM-05 | Tax seam and conditional R2 module | FR-TAX-01, FR-TAX-02 | DATABASE_DESIGN, DECISIONS ADR-010 | Schema tests for reserved columns | T-035, T-036 |
