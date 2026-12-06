# Database design

**Purpose:** the logical schema, constraints, triggers, transaction boundaries and migration rules for SQLite. Rules behind the columns are in `DOMAIN_RULES.md`. **Status:** approved at Gate 2 (4 Dec 2026). Persistence stays behind repository interfaces, so SQLite is replaceable.

## 1. Conventions

- SQLite in STRICT mode. WAL journal, `synchronous=FULL`, `foreign_keys=ON` on every connection. Ids, money, quantities and costs are INTEGER; names and UTC timestamps (ISO 8601) are TEXT; **no REAL column exists**.
- Suffixes: `_minor` cents, `_milli` thousandths of a base unit, `_e4` cost in 1/10,000 cent per base unit, `_bp` basis points.
- Every append-only row has a monotonic `seq` from the `counters` table.
- Explicit SQL only, always parameterized. No ORM change tracking.
- SQLite-specific features used: STRICT tables, partial unique indexes, `RAISE()` in triggers, `RETURNING` for counters, WAL mode. A different engine needs an equivalent of each.

## 2. Entity map

```mermaid
erDiagram
  PRODUCTS ||--o{ SELLABLE_ITEMS : has
  SELLABLE_ITEMS ||--o{ ITEM_UNITS : has
  ITEM_UNITS ||--o{ BARCODES : identified_by
  SELLABLE_ITEMS ||--|| STOCK_LEVELS : cached_state
  SELLABLE_ITEMS ||--o{ STOCK_MOVEMENTS : moves
  SUPPLIERS ||--o{ RECEIPTS : supplies
  RECEIPTS ||--o{ RECEIPT_LINES : contains
  SALES ||--o{ SALE_LINES : contains
  SALES ||--o{ RETURNS : reversed_by
  RETURNS ||--o{ RETURN_LINES : contains
  SALE_LINES ||--o{ RETURN_LINES : returned_in
  CUSTOMERS ||--o{ SALES : buys
  CUSTOMERS ||--o{ REPAYMENTS : pays
  SALES ||--o{ CUSTOMER_LEDGER : invoice
  CUSTOMERS ||--o{ CUSTOMER_LEDGER : owes
  CASH_SESSIONS ||--o{ CASH_ENTRIES : holds
  CASH_SESSIONS ||--o{ SALES : during
```

Sales, returns and repayments are the documents. Each writes append-only rows to `stock_movements`, `customer_ledger` and `cash_entries` in one transaction (Section 4).

## 3. Tables

### Reference and settings

- `settings` (key, value, updated_at); changes are audited.
- `schema_migrations` (version, applied_at, app_version, checksum).
- `counters` (name, next_value): series `sale`, `credit_note`, `repayment`, `opening_balance`, `receipt`, and the global `seq`.
- `units` (code unique, name_en, name_si, decimals_allowed 0 to 3, is_active).
- `categories` (name_en, name_si, parent, is_active).

### Catalogue

- `products` (name_en, name_si, category, brand, is_active).
- `sellable_items` (product, variant_label, sku unique, base_unit, is_active).
- `item_units` (sellable_item, unit, factor_milli > 0, is_purchase, is_selling, price_minor, default_cost_minor, is_default, is_active; unique per item and unit).
- `barcodes` (code, item_unit, kind MANUFACTURER or SHOP; unique per code and item unit; shop codes unique overall).
- `price_history` (item_unit, old and new price, time, audit link). Immutable.

### Stock and buying (immutable except `stock_levels`)

- `suppliers` (name, phone, address, notes, is_active).
- `receipts` (receipt_no, idempotency_key, supplier, supplier_invoice_no, received_on, reverses_id, posted_at, seq, operator) and `receipt_lines` (receipt, item, item_unit, qty_unit_milli, unit_cost_minor, qty_base_milli, cost_e4).
- `stock_movements` (seq, sellable_item, type OPENING, RECEIPT, SALE, RETURN, ADJUSTMENT or RECEIPT_REVERSAL, qty_milli signed and not zero, cost_e4, value_minor, source kind and id, reason, time, operator).
- `stock_levels` (sellable_item, on_hand_milli, avg_cost_e4, last_seq): a mutable cache updated in the same transaction and checked by the reconciler.

### Documents (immutable except `drafts`)

- `sales` (kind SALE or OPENING_BALANCE, receipt_no unique, idempotency_key unique, session, customer, completed_at, seq, subtotal, line and bill discount totals, rounding, total, cash_minor, credit_minor, tendered_minor, change_minor, operator, counter_user; reserved nullable tax columns price_mode, seller_tin, buyer_tin). CHECKs: cash + credit = total; tendered - change = cash; credit above zero requires a customer.
- `sale_lines` (sale, line_no, sellable_item, item_unit, qty_unit_milli, qty_base_milli, unit_price_minor, gross, line_discount, bill_discount_alloc, net, cost_e4, cost_value_minor, price_override, negative_stock; reserved nullable tax_code, tax_rate_bp, tax_minor; unique per sale and line_no).
- `returns` (return_no unique, idempotency_key unique, sale, kind PARTIAL or CANCELLATION, session, reason, total_minor, reduction_minor, cash_refund_minor, seq, operator). CHECK: reduction + cash refund = total.
- `return_lines` (return, sale_line, qty_unit_milli, qty_base_milli, value_minor, restock, cost_e4, loss_minor).
- `repayments` (repayment_no unique, idempotency_key unique, customer, session, amount_minor > 0, seq, operator).
- `drafts` (kind HELD or AUTOSAVE, payload_json, updated_at): mutable and deletable, not a financial record.

### Customers and cash

- `customers` (name, phone, address, notes, is_active, created_at).
- `customer_ledger` (seq, customer, invoice = sale_id NOT NULL, entry_type, amount_minor not zero, repayment, return, reason, time, operator, owner_authorized). Trigger: an invoice's outstanding may never go below zero.
- `cash_sessions` (opened_at, opening_minor, closed_at, counted_minor, expected_minor, variance_minor, status). Partial unique index on status OPEN; a trigger allows only one change, OPEN to CLOSED.
- `cash_entries` (seq, session, entry_type, amount_minor signed and not zero, source kind and id, reason, time, operator, owner_authorized). Trigger: the session must be OPEN.

### Control and operations

- `audit_log` (seq, time, event_type, entity kind and id, operator, counter_user, owner_authorized, before_json, after_json, note); immutable.
- `owner_credentials`, `operator_credentials` (hash, salt, KDF parameters, failed_attempts, locked_until); `clock_state` (last_seq, last_timestamp).
- `backup_destinations`, `backup_history`, `print_jobs` (QUEUED, PRINTING, DONE, FAILED; non-financial), `import_batches` (file hash, status).
- `tax_outbox` (event_type, payload_json, created_at, processed_at): created now as the agreed seam; nothing reads it in R1.

### Immutability

Triggers abort UPDATE and DELETE on: receipts, receipt_lines, stock_movements, sales, sale_lines, returns, return_lines, repayments, customer_ledger, cash_entries, audit_log, price_history. Mutable tables (catalogue, customers, suppliers, settings, credentials, drafts, stock_levels, print_jobs) change only through application services that write an audit row where `SECURITY.md` requires one.

## 4. Transactions

Every document is one transaction opened with an immediate write lock. No transaction is held open across printing, user input or any other I/O.

| Document | Tables written in its transaction | Idempotency key | Number series |
|---|---|---|---|
| Sale | sales, sale_lines, stock_movements, stock_levels, customer_ledger (if credit), cash_entries (if cash), audit_log, counters | Yes | sale |
| Return or cancellation | returns, return_lines, stock_movements and stock_levels (restocked lines), customer_ledger (reduction), cash_entries (refund), audit_log, counters | Yes | credit_note |
| Repayment | repayments, customer_ledger (one entry per invoice settled), cash_entries, audit_log, counters | Yes | repayment |
| Stock receipt or its reversal | receipts, receipt_lines, stock_movements, stock_levels, audit_log, counters | Yes | receipt |
| Manual stock correction | stock_movements, stock_levels, audit_log | Yes | none |
| Cash-in or cash-out | cash_entries, audit_log | Yes | none |
| Session open or close | cash_sessions, audit_log | No (state check) | none |
| Import batch | catalogue rows, opening-stock movements, customers with legacy invoices and ledger entries, import_batches, audit_log | File hash | opening_balance |

## 5. The reconciler

One component, used by tests, the weekly integrity check, before every backup and on demand. It verifies: stock cache equals the sum of movements; replaying movements reproduces each average; sale totals equal line totals; cash plus credit equals total; every invoice's outstanding is at least zero and equals its entries; customer balance equals the sum of invoice outstanding; ledger credit equals each sale's credit portion; return totals never exceed sales; session expected cash equals opening plus entries; receipt numbers have no gaps; sequence numbers only increase. Every automated scenario test ends by running it.

## 6. Migrations

- Forward-only numbered migrations, each recorded with a checksum and the app version that ran it.
- Each runs in a transaction, after a verified backup, followed by a quick integrity check on real data.
- R1 migrations only add: columns are not dropped or reinterpreted, so an older backup always restores into a newer app.
- Tests: build from empty through every migration; upgrade a fixture database with realistic data from each released version; restore every old backup format.
- Update orchestration and rollback are in `BACKUP_AND_RECOVERY.md` and `DEPLOYMENT_GUIDE.md`.

## 7. Open point

The scales in `DOMAIN_RULES.md` section 2 are confirmed by spike S-3 before the first schema migration is written [S].
