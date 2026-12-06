# Business requirements

**Purpose:** the business-level baseline. Numbered functional and non-functional requirements are in `SRS.md`; exact calculation rules are in `DOMAIN_RULES.md`. **Status:** approved at Gate 0 (2 Dec 2026), amended by `DECISIONS.md`.

## 1. Business needs

The shop sells goods with very different characteristics: rice bought in 50 kg sacks and sold by weight, cement sold by the bag, cable bought on rolls and sold by the metre, electronics sold by the piece. The shop sells on credit to regular customers and takes repayments later. One person usually runs the counter; the owner authorizes sensitive actions with a PIN. The shop must keep trading through power cuts and without internet.

## 2. Scope

**R1, first-shop go-live:** catalogue with units and variants; barcodes and label PDFs (fixed presets); inventory with weighted-average cost; receiving; checkout with cash, credit and mixed payment, discounts, held sales; returns and cancellations; customer credit ledger, repayments and statements; cash sessions; English and Sinhala interface and receipts; reports with Excel and CSV export; CSV and Excel import; audit; owner PIN; local, USB and synced-folder backups with tested restore; installer, first-run wizard and diagnostics.

**R2, commercial release:** native Google Drive upload; automatic updates with signed packages; configurable label layouts; licence enforcement; code-signed installer; receipt logo; customer merge; tax and fiscal compliance module (scope depends on the unpublished IRD secured-POS specification); manuals and training.

**Excluded from the initial release** (each has a seam kept open): multiple counters or branches; supplier payments and credit; purchase returns; physical stocktaking; expiry and batch tracking; low-stock alerts; tax calculation (R1); accounting or ERP; non-cash payment providers; weighing-scale integration; Tamil.

## 3. Closed decisions

Full text and dates are in `DECISIONS.md`.

| ID | Decision |
|---|---|
| D-01 | Refunds on credit and mixed invoices are receivable-first |
| D-02 | One reversal mechanism; cancellation is a full return, always owner-authorized |
| D-03 | Owner-PIN matrix (see `SECURITY.md`); discount ceiling default 5%; no cached owner mode |
| D-04 | Cash-in and cash-out entries with reason and PIN |
| D-05 | Many cash sessions per day, one open at a time; close blocked by held sales |
| D-06 | Costing rules at zero or negative stock |
| D-07 | Returned goods restocked at original cost; damaged lines record a loss |
| D-08 | Random backup key never derived from the PIN; printed recovery sheet |
| D-09 | R1 off-site backup through a synced folder; native Google upload in R2 |
| D-10 | Backup after each day-close and hourly; loss window at most 1 hour with USB attached |
| D-11 | Barcode maps to an item unit; symbology decided after the scanner test |
| D-12 | Money at 2 decimals; optional bill rounding, off by default |
| D-13 | Optional Sinhala product names with English fallback; per-shop receipt language; Tamil excluded |
| D-14 | R1 manual installer, versioned migrations, licence seam, no hardware binding |
| D-15 | R1 and R2 phasing |
| D-16 | No tax calculation in R1; tax-ready models |
| D-17 | Credit customers need name and phone; no ID numbers |
| D-18 | VAT-registered market is a conditional R2 target; build tax seams in R1 |

## 4. Assumptions (with what changes if wrong)

- **A-01** The shop laptop runs Windows 10 22H2 (i5, 8 GB RAM, storage type unknown). R1 supports Windows 10 and 11. If the real machine is weaker, performance targets are re-baselined.
- **A-02** The printer is an 80mm USB ESC/POS model with a Windows driver. If raster printing fails, see the fallback in `HARDWARE_INTEGRATION.md`.
- **A-03** The scanner is a keyboard-wedge model that sends Enter.
- **A-04** Quantities are keyed in by hand; no scale integration.
- **A-05** No cash drawer unless the shop has one; drawer pulse is a setting, off by default.
- **A-06** Sizing for tests: up to 20,000 sellable items, 500 bills a day, 3,000 customers, 5 years of history.
- **A-07** The owner can reach the counter to enter the PIN.
- **A-08** The first shop is not VAT-registered; prices are tax-inclusive.
- **A-09** One time zone (Asia/Colombo), LKR, Western digits.

## 5. Business workflows

Screen-level detail is in `ARCHITECTURE.md` (screens) and the rules in `DOMAIN_RULES.md`.

- **WF-01 Open the day:** log in, open a session with the opening cash prefilled from the last counted close, read any backup warnings.
- **WF-02 Cash sale:** scan, search or tap items; adjust quantity or unit; optional discount (PIN above the ceiling); pay cash; read the change; complete; the receipt prints.
- **WF-03 Credit or mixed sale:** as WF-02, choose or quick-register the customer, enter the cash part; the rest becomes credit.
- **WF-04 Unknown barcode:** link to an existing item or create one (PIN).
- **WF-05 Repayment:** find the customer, enter cash, accept oldest-first allocation or choose invoices.
- **WF-06 Return or cancellation:** find the invoice, select lines, owner PIN and reason, review the debt-reduction and cash-refund split, mark damaged lines, confirm.
- **WF-07 Receiving:** PIN, supplier, lines, post; correct mistakes by void and re-enter.
- **WF-08 Manual stock correction:** PIN, item, counted quantity or difference, reason.
- **WF-09 Cash-in or cash-out:** PIN, amount, direction, reason.
- **WF-10 Close the day:** resolve held carts, count cash, read shortage or excess, close, print summary, backup runs.
- **WF-11 Disaster recovery:** new PC, install, restore from backup with the recovery sheet, integrity check, continue.
- **WF-12 Go-live data load:** import catalogue, customers with opening balances and opening stock; spot-check; first backup and restore test; open the first session.

## 6. Open items

- **OPEN-01** Shop hardware facts still unanswered: CPU generation, storage type, touchscreen, printer and scanner models, cash drawer, scale, owner presence, catalogue size.
- **OPEN-03** Sinhala test print on the shop printer (also spike S-2).
- **OPEN-04** R1 installer integrity is a published SHA-256; Authenticode signing is R2 (stands unless changed).
- **OPEN-07** IRD secured-POS specification, approval process and prescribed date: monitor and ask the IRD.
