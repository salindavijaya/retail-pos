# Software requirements specification

**Purpose:** the numbered, testable requirements. Each has an ID, a release (R1 first-shop go-live, R2 commercial), and "shall" wording. Business background is in `REQUIREMENTS.md`; calculation rules are in `DOMAIN_RULES.md`; schema is in `DATABASE_DESIGN.md`. **Status:** approved baseline v1.0 (Gate 0, 2 Dec 2026) with amendments folded in. A requirement without a release is R1. Quantities, money and cost never use binary floating point.

## Catalogue and units (CAT)

- **FR-CAT-01** A product holds name, optional Sinhala name, unique internal SKU, category, optional brand, base unit and status (active or inactive).
- **FR-CAT-02** Products may be simple or have variants; every sellable item (a simple product or a variant) has its own inventory identity.
- **FR-CAT-03** Each sellable item defines one base unit, one purchase unit and one or more selling units. Every unit has a conversion factor to the base unit; every selling unit has its own price; one selling unit is the default.
- **FR-CAT-04** Conversion factors belong to the sellable item, not to a global unit list, and cannot be edited once the unit appears on any document.
- **FR-CAT-05** Items are deactivated, never deleted. Inactive items cannot be sold or received but stay visible in history. An item referenced by any document can never be deleted.
- **FR-CAT-06** Categories and units (with Sinhala names and allowed decimal places) are owner-configurable.
- **FR-CAT-07** Lookup by name in either script, SKU, barcode or category, usable by touch and keyboard.
- **FR-CAT-08** Changes to purchase cost or selling price need the owner PIN and are audited with old and new values; price history is kept.
- **FR-CAT-09** A duplicate SKU is rejected; a duplicate name warns.
- **FR-CAT-10** Scanning an unknown barcode at checkout offers "link to an existing item" or "create item"; creating an item needs the owner PIN.

## Barcodes and labels (BAR)

- **FR-BAR-01** A barcode maps to one (sellable item, selling unit); an item unit may have several barcodes, each typed manufacturer or shop-generated.
- **FR-BAR-02** A scan matching several items lets the cashier choose; a scan matching none follows FR-CAT-10. Entering a barcode already used by another item warns.
- **FR-BAR-03** Shop barcodes can be generated for items without one, singly or in bulk, unique within the shop. Symbology is decided after the scanner and label tests (S-6, S-8).
- **FR-BAR-04** Downloadable PDF of barcode labels for chosen items and counts, using fixed layout presets; each label shows item name, barcode, readable code and optionally the price.
- **FR-BAR-05** (R2) Configurable label layouts (rows, columns, label size, margins, gaps) with an alignment test page.
- **FR-BAR-06** No label printer is required; the PDF is saved to a folder the owner chooses.

## Inventory and costing (INV)

- **FR-INV-01** Stock on hand reconciles at all times to the item's stock movements. Every movement records time, type, base-unit quantity, cost snapshot, source document, operator and reason where applicable.
- **FR-INV-02** Negative stock is allowed; selling beyond on-hand shows a warning the operator must acknowledge; such items appear in a negative-stock report.
- **FR-INV-03** Weighted-average cost per base unit follows `DOMAIN_RULES.md` (SPEC-C).
- **FR-INV-04** Each sale line stores the average-cost snapshot at sale time; it is never restated.
- **FR-INV-05** Manual stock correction needs the owner PIN and a reason; it is recorded at the current average cost and does not change the average.
- **FR-INV-06** Stock-adjustment history is searchable by item, date and reason.
- **FR-INV-07** Inventory valuation is quantity times average cost; negative-quantity items are listed separately and left out of the total.
- **FR-INV-08** Cost is stored at higher precision than money; one central rounding implementation is used everywhere.
- **FR-INV-09** The movement design allows batch/expiry tracking and stocktake to be added later without rewriting history.

## Pricing and discounts (PRC)

- **FR-PRC-01** Selling prices are fixed per selling unit and owner-configurable.
- **FR-PRC-02** A one-off line price override at checkout needs the owner PIN, is audited, and leaves the catalogue price unchanged.
- **FR-PRC-03** Line discounts and a bill discount, each as a percentage or fixed amount.
- **FR-PRC-04** Discounts up to the owner-set ceiling (default 5%) need no PIN; above it the owner PIN is required.
- **FR-PRC-05** The line discount applies first; the bill discount is then allocated pro-rata to lines (residual to the largest line) and stored per line.
- **FR-PRC-06** A total can never be negative; selling below current average cost warns but does not block.
- **FR-PRC-07** A completed sale line permanently stores unit price, discounts, net and cost snapshot.
- **FR-PRC-08** Money has 2 decimals; optional bill rounding to the nearest rupee is an explicit line, off by default.

## Purchasing and receiving (PUR)

- **FR-PUR-01** Recording a stock receipt needs the owner PIN.
- **FR-PUR-02** A receipt holds supplier, date, optional supplier invoice number, and lines of item, quantity, purchase unit and unit cost.
- **FR-PUR-03** Posting converts to base units, creates movements and recalculates average cost in posting order; a backdated receipt affects reports only.
- **FR-PUR-04** Suppliers hold a name and basic details and are deactivated, never deleted.
- **FR-PUR-05** Purchase history can be searched by date, supplier and item.
- **FR-PUR-06** A posted receipt is immutable; a correction posts a reversal and then a new receipt, with owner PIN and reason.
- **FR-PUR-07** Excluded: supplier payments, supplier credit, purchase returns.

## Sales and checkout (SAL)

- **FR-SAL-01** Items are added by barcode scan, search, or touch selection by category.
- **FR-SAL-02** The operator can edit quantity (numeric pad, decimals as the unit allows), change the selling unit and remove lines.
- **FR-SAL-03** Payment is cash, credit or mixed. Change is computed on the cash portion only; a credit portion needs a customer; cash tendered above the total with a credit portion creates no credit.
- **FR-SAL-04** A customer can be registered during checkout with the FR-CUS-01 fields.
- **FR-SAL-05** Held sales can be saved, listed and resumed; they have no stock effect, survive restarts and use no receipt number.
- **FR-SAL-06** The in-progress cart is persisted; after a crash or power cut the operator is offered a restore on restart.
- **FR-SAL-07** An unfinished sale can be cancelled; cancelling a non-empty cart records item count and total in the audit log.
- **FR-SAL-08** Completing a sale is one atomic transaction covering sale, lines, payments, stock movements, credit-ledger entries, cash entries, receipt number and audit. A repeated submit never creates a duplicate sale.
- **FR-SAL-09** The receipt number is assigned at completion; it is unique, sequential and never reused.
- **FR-SAL-10** Printing happens after commit. A printer failure never blocks or rolls back a sale; the operator is told and can reprint.
- **FR-SAL-11** Sales can be searched by receipt number, date range, customer and amount; reprinting is available.
- **FR-SAL-12** Completed sales are never physically deleted.
- **FR-SAL-13** A sale needs an open cash session; if none is open the operator is prompted to open one.

## Returns and cancellation (RET)

- **FR-RET-01** A return or cancellation references an original completed invoice; returns without a receipt are not supported.
- **FR-RET-02** Partial returns are by line and quantity in the sold unit; cumulative returns cannot exceed the sold quantity.
- **FR-RET-03** Cancellation is a full return of all remaining quantity, labelled as a cancellation in reports; a same-session shortcut uses the same mechanism.
- **FR-RET-04** Every return, cancellation and refund needs the owner PIN and a reason.
- **FR-RET-05** Return value per line is the original net line amount (after the allocated bill discount) pro-rated as in SPEC-R, never at current prices.
- **FR-RET-06** Refunds are receivable-first (D-01): the refund first reduces the invoice's outstanding amount; only the excess is paid in cash, and never more than was received against that invoice (a return that would exceed it is rejected).
- **FR-RET-07** Returned stock re-enters at the original line cost; a per-line "damaged, do not restock" leaves stock unchanged and records a loss at that cost.
- **FR-RET-08** The original invoice is never altered; reversals are separate linked records for stock, ledger and cash.
- **FR-RET-09** A return receipt (credit note) is printed and identifiable as such.
- **FR-RET-10** A cash refund is recorded in the open cash session.
- **FR-RET-11** An exchange is a return plus a new sale.

## Customers and credit (CUS)

- **FR-CUS-01** A customer holds name, phone, optional address and notes, and status. Name and phone are mandatory for credit customers; a duplicate phone warns; no ID numbers are collected.
- **FR-CUS-02** Any customer may buy on credit; there is no mandatory limit; credit sales need no owner PIN.
- **FR-CUS-03** The customer credit ledger is append-only (credit sale, repayment, return reduction, adjustment, write-off, opening balance). The balance is the sum of entries, never a stored field.
- **FR-CUS-04** Every ledger entry belongs to an invoice; invoice outstanding is the sum of its entries and never negative; customer balance equals the sum of invoice outstanding.
- **FR-CUS-05** Repayments are cash only, full or partial, allocated oldest-first automatically or to manually selected invoices; overpayment is rejected.
- **FR-CUS-06** Adjustments and write-offs need the owner PIN and a reason and target one invoice.
- **FR-CUS-07** A customer statement for any period shows opening balance, invoices, repayments, reductions, adjustments and closing balance, on screen and as PDF.
- **FR-CUS-08** Customer payment history and outstanding balances, with ageing buckets (0 to 30, 31 to 60, 61+ days).
- **FR-CUS-09** Customer import with an opening balance per customer, created as a dated "legacy balance" invoice with no stock effect.
- **FR-CUS-10** Customers can be edited and deactivated; a customer with a non-zero balance cannot be deactivated. Merging duplicates is R2.

## Cash sessions (CSH)

- **FR-CSH-01** A session opens with an opening cash amount prefilled from the previous counted close; a difference is flagged.
- **FR-CSH-02** Many sessions per day, one open at a time, identified by ID rather than date.
- **FR-CSH-03** Expected closing cash = opening + cash sales + cash repayments + cash-in - cash refunds - cash-out. "Cash sales" means cash retained (tendered minus change); credit portions never count.
- **FR-CSH-04** Cash-in and cash-out entries hold amount and reason and need the owner PIN.
- **FR-CSH-05** Closing records counted cash and shows shortage or excess; it is blocked while held sales exist.
- **FR-CSH-06** A closed session is immutable and never reopened; shortage or excess is a report item, not a ledger posting.
- **FR-CSH-07** A refund counts in the session where the cash is paid out, even for an earlier day's invoice.
- **FR-CSH-08** A session summary can be printed on 80mm and exported.
- **FR-CSH-09** A session open longer than a configurable period (default 24 hours) raises a warning.
- **FR-CSH-10** If the system clock is behind the last recorded transaction by more than 5 minutes, sales are blocked until the owner confirms the date by PIN; a monotonic sequence number is stored beside every timestamp.

## Receipts (RCP)

- **FR-RCP-01** Receipt content: shop name, address, telephone, receipt number, date and time, item names, quantities with units, unit prices, line totals, discounts, grand total, cash received, change, payment breakdown.
- **FR-RCP-02** Credit and mixed receipts also show customer name, credit amount and the customer's outstanding balance after the sale.
- **FR-RCP-03** Receipt language is a per-shop setting independent of the interface language; in Sinhala, item names use the Sinhala name when present and English otherwise.
- **FR-RCP-04** Reprints are marked COPY and each reprint is counted and audited.
- **FR-RCP-05** Repayment and return receipts print with their own titles.
- **FR-RCP-06** No tax lines in R1; layout and data model leave room for them.
- **FR-RCP-07** Receipt header lines and footer are owner-configurable; a logo is R2.
- **FR-RCP-08** Sinhala output is verified on the actual printer model before release (S-2); the fallback in `HARDWARE_INTEGRATION.md` applies if legibility or speed is inadequate.

## Reports and export (RPT)

- **FR-RPT-01** Reports: daily sales; product sales; gross profit estimate; inventory and valuation; purchase history; sales history; discounts; cancellations and returns; cash reconciliation; customer outstanding and payment history; negative stock.
- **FR-RPT-02** Daily and monthly ranges; on screen, A4 PDF, XLSX and CSV (UTF-8 with BOM so Excel shows Sinhala correctly).
- **FR-RPT-03** Profit, cost, valuation and purchase-history reports need the owner PIN.
- **FR-RPT-04** Figures are computed from transactions, ledgers and movements, not cached totals, and must reconcile to them (tested).
- **FR-RPT-05** Gross profit is labelled an estimate.

## Import (IMP)

- **FR-IMP-01** Import products, variants, SKUs, barcodes, categories, units, costs, prices and opening stock from CSV or XLSX using published templates.
- **FR-IMP-02** Preview, validation, duplicate detection and a downloadable row-level error report come before any commit.
- **FR-IMP-03** Commit is all-or-nothing per batch; a failed batch changes nothing; re-importing the same file creates no duplicates.
- **FR-IMP-04** Opening stock creates auditable opening-stock movements with cost.
- **FR-IMP-05** A verified full backup is taken automatically before every import commit.
- **FR-IMP-06** UTF-8 files (BOM tolerant) with Sinhala preserved.
- **FR-IMP-07** Customer and opening-balance import follows FR-CUS-09.
- **FR-IMP-08** The catalogue can be exported to CSV for round-trip editing.

## Hardware (HW)

- **FR-HW-01** USB HID scanner in keyboard-wedge mode; prefix and suffix configurable; a scan-test screen.
- **FR-HW-02** 80mm USB ESC/POS printer through the Windows spooler; the test print covers text, a Sinhala sample, a barcode and the cutter.
- **FR-HW-03** Connection tests for printer, scanner, touchscreen and drawer.
- **FR-HW-04** Optional cash-drawer pulse through the printer, off by default.
- **FR-HW-05** Full keyboard and mouse operation alongside touch, with documented shortcuts.
- **FR-HW-06** A supported-hardware list is maintained in the documentation.

## Backup and recovery (BKP)

- **FR-BKP-01** Encrypted, integrity-verified backups, created once in a local store and replicated to removable USB drives (automatically on arrival, identified by volume identity) and to a chosen folder such as a Google Drive for desktop sync folder.
- **FR-BKP-02** (R2) Native Google Drive upload.
- **FR-BKP-03** The backup key pair is generated at setup; the PC keeps only the public key; the private key exists only on the printed recovery sheet, which also carries the PIN-reset code. Setup forces printing and a confirmation step. The vendor keeps no copy. Every restore needs the sheet.
- **FR-BKP-04** A full backup runs after each day-close and at least every 24 hours; an incremental backup runs hourly while the app runs and new rows exist; a manual backup is available; a full backup is forced before import, migration, update and restore.
- **FR-BKP-05** Every backup is verified right after creation; failure raises a persistent in-app alert and the file is quarantined.
- **FR-BKP-06** Retention: fulls daily for 30 days, weekly for 12 weeks, monthly for 12 months; incrementals kept 48 hours past the next verified full. The newest three verified fulls and their incrementals are never pruned, and nothing is pruned while the newest backup has failed verification.
- **FR-BKP-07** A status screen shows last success per destination, the age of the last off-device and off-site-capable backup, with escalating warnings (defaults 24 hours, 72 hours, 7 days).
- **FR-BKP-08** A local-only configuration shows a standing notice that it does not protect against disk failure.
- **FR-BKP-09** Restore needs the owner PIN, a chosen restore point and the recovery key; it saves a safety copy first, verifies the result, migrates an older backup and refuses a newer one.
- **FR-BKP-10** Restore onto a different PC from a fresh install using the recovery sheet is supported and tested.
- **FR-BKP-11** Targets: local restore within 15 minutes and Drive restore within 30 minutes on the A-06 dataset at the stated connection speed.
- **FR-BKP-12** No screen deletes business data; backups are removed only by retention pruning.

## Updates and migrations (UPD)

- **FR-UPD-01** R1 updates are installed from a vendor-supplied installer with a published SHA-256.
- **FR-UPD-02** Before any update the app takes and verifies a full backup, and the owner PIN approves installation.
- **FR-UPD-03** Database migrations are versioned and forward-only; on failure the app restores the pre-migration copy, refuses to run on a half-migrated database and explains what happened.
- **FR-UPD-04** Rollback is the pre-update verified backup plus the previous installer.
- **FR-UPD-05** A version and update-history screen.
- **FR-UPD-06** The app never needs an online check to operate.
- **FR-UPD-07** (R2) Update check, background download, owner-approved installation, never during a sale.
- **FR-UPD-08** (R2) Signed update packages verified before install; Authenticode-signed installer.

## Security and audit (SEC)

- **FR-SEC-01** Starting the app needs the shared operator credential; an idle lock is configurable (default off).
- **FR-SEC-02** Owner PIN: at least 6 digits, hashed with Argon2id at or above the OWASP minimum, progressive persisted lockout, every failure audited (details in `SECURITY.md`).
- **FR-SEC-03** The authorization matrix in `SECURITY.md` is enforced at the moment of each action; there is no cached owner mode.
- **FR-SEC-04** The PIN can be changed with the current PIN or reset with the recovery code; both are audited.
- **FR-SEC-05** An optional "counter user" selector without a password is recorded on every event.
- **FR-SEC-06** The audit log is append-only and covers the event types in `SECURITY.md`; each entry records time, sequence, operator, owner-authorized flag and before/after values.
- **FR-SEC-07** No application path edits or deletes posted financial records, and the database rejects UPDATE and DELETE on them. File-level tampering is detectable only after the fact; that is the stated limit of the guarantee.
- **FR-SEC-08** No live-database encryption in R1; Windows disk encryption is recommended in the deployment guide (ADR-003).
- **FR-SEC-09** Only one instance of the app can run against a database.
- **FR-SEC-10** The audit log is viewable by the owner only.

## Installation and configuration (INS)

- **FR-INS-01** Offline installer that creates the database and a desktop shortcut, with optional start at login; the uninstaller preserves business data by default.
- **FR-INS-02** Business data lives in a documented machine-wide location outside the program folder.
- **FR-INS-03** First-run wizard: languages, shop details, operator credential and owner PIN, recovery sheet, printer, scanner, backup destinations, initial data.
- **FR-INS-04** Owner-configurable settings (owner PIN): shop details, receipt branding, languages, currency, hardware, categories and units, backup destinations and schedule, discount ceiling.
- **FR-INS-05** English and Sinhala interface; all strings externalized; Sinhala font bundled.
- **FR-INS-06** A licence-check seam exists that enforces nothing and binds nothing to hardware.
- **FR-INS-07** (R2) Signed licence file with a transfer path after PC failure.
- **FR-INS-08** Windows 10 22H2 and Windows 11 are supported platforms in R1.
- **FR-INS-09** The app starts automatically after a Windows restart; shutdown closes the database cleanly; an abrupt shutdown recovers on the next start.
- **FR-INS-10** After a Windows restart the app is ready to sell within the NFR-REC-01 target.

## Diagnostics (DIA)

- **FR-DIA-01** Error logs with rotation (14 days or 50 MB).
- **FR-DIA-02** An exportable diagnostic bundle with sensitive data filtered: customer names and phones masked; no PIN, keys or recovery data.
- **FR-DIA-03** The database integrity check and the reconciler run on demand, weekly, and before backup and update.
- **FR-DIA-04** Backup status and history, hardware test tools, and version and update history are viewable.

## Tax seam (TAX)

- **FR-TAX-01** (R1 design constraint, no tax UI or calculation) Per-line tax code and rate fields with an inclusive/exclusive price mode; seller and buyer TIN fields; a receipt-number series that can become a tax-invoice series; immutable invoice snapshots; credit-note links on returns; an outbox table of events to report that nothing reads in R1.
- **FR-TAX-02** (R2, scope conditional) A tax and fiscal compliance module: tax-invoice format, TIN fields, tax credit and debit notes, VAT schedule export and, if required, approved secured-POS features and real-time transmission with offline store-and-forward. Scope waits for the IRD specification (OPEN-07).

## Non-functional requirements

- **NFR-DUR-01** Once a transaction is reported saved it survives an application crash. For power loss with healthy storage the target is the same, subject to database durability settings and the drive honouring flush requests (S-4). It is a target, not an absolute guarantee.
- **NFR-DUR-02** Loss windows: crash or power loss costs only the uncommitted bill; device failure costs at most 1 hour with USB attached and 24 hours otherwise; total local loss costs everything since the last off-site copy, stated plainly in the deployment guide.
- **NFR-PERF-01** (provisional until measured on the shop laptop) Scan-to-line within 300 ms, search within 300 ms, sale completion excluding printing within 1 s, day report within 5 s, monthly report within 15 s, on the A-06 dataset.
- **NFR-PERF-02** Backups run in the background without perceptible checkout slowdown.
- **NFR-REC-01** The app is ready to sell within N seconds of login after a restart or crash (provisional N = 20, set after measuring).
- **NFR-REL-01** No transaction is ever partially applied; a 30-day continuous run shows no unbounded memory growth and no database growth beyond data volume.
- **NFR-AVL-01** Every function except update download and cloud upload works with no internet.
- **NFR-USE-01** Touch targets in checkout are at least 48 px; minimum display 1366x768; a complete sale is possible by keyboard alone and by touch alone; English is plain; Sinhala is reviewed by a native speaker.
- **NFR-L10N-01** Unicode throughout; Western digits; LKR by default.
- **NFR-SEC-01** No secrets (PINs, keys, recovery codes) in logs, diagnostics or exports.
- **NFR-MNT-01** A maintainable monolith with versioned migrations; automated tests cover money, stock, ledger and cash rules before any related ticket closes.
- **NFR-COMP-01** 64-bit Windows 10 22H2 or Windows 11, 4 GB RAM minimum (shop laptop has 8 GB), SSD strongly recommended, 1366x768 display.
- **NFR-PRIV-01** Collect only the customer data in FR-CUS-01; legal obligations are verified (Sri Lanka's Personal Data Protection Act No. 9 of 2022 applicability is still to be confirmed).
- **NFR-DATA-01** Designed for the A-06 volumes with five years of history.
