# Domain rules

**Purpose:** the exact rules for money, quantity, units, cost, pricing, sales, returns, credit and cash. Code and tests must match this document. Worked examples are **golden test vectors**: each must exist as an automated test. **Status:** approved at Gate 2 (4 Dec 2026). Items marked [S] depend on a hardware or numeric spike and may change if it fails.

If a rule here seems wrong or incomplete, stop and raise it on the ticket. Do not invent a rule.

## 1. Data invariants

These hold after every committed transaction.

| ID | Invariant | Enforced by |
|---|---|---|
| INV-01 | A completed sale and all its effects (lines, payments, stock movements, ledger entry, cash entry, receipt number, audit) commit together or not at all | One database transaction; kill-mid-transaction tests |
| INV-02 | Posted financial records are never updated or deleted | Triggers that abort UPDATE and DELETE; no UI path |
| INV-03 | Stock on hand equals the sum of an item's movements; its average cost equals a replay of those movements in sequence order | Cache updated in the same transaction; reconciler |
| INV-04 | Sale payments sum to the payable total; a credit portion needs a customer; change applies to cash only | Domain rules plus CHECK constraints |
| INV-05 | Every ledger entry belongs to an invoice; invoice outstanding is the sum of its entries and never negative; customer balance is the sum of invoice outstanding | NOT NULL foreign key, insert trigger, reconciler |
| INV-06 | Returned quantity per sale line never exceeds sold quantity; returned value never exceeds the line's net; the last return takes the exact remainder | Trigger plus domain rule |
| INV-07 | A cash refund never exceeds the cash actually received against that invoice | Domain rule; reconciler |
| INV-08 | Expected cash equals opening cash plus the session's cash entries; credit amounts never create cash entries | Domain rule; reconciler |
| INV-09 | At most one session is open; cash entries go only into an open session; a closed session never changes | Partial unique index plus triggers |
| INV-10 | Receipt numbers of completed sales are unique, ascending and never reused; drafts and cancelled carts consume none | Counter row updated inside the sale transaction; UNIQUE |
| INV-11 | A sale line keeps the price, discount, net and cost in force at sale time | Snapshot columns on immutable rows |
| INV-12 | Every sensitive action writes its audit row in the same transaction | Application service; a test fails when missing |
| INV-13 | Sequence numbers increase monotonically; a timestamp behind the last sequence needs owner confirmation | Counter row; clock guard |
| INV-14 | Money, quantity and cost are integers; no floating-point type appears in the schema or in money code | STRICT tables, analyzer rule, review checklist |
| INV-15 | Repeating a submit with the same idempotency key returns the original document and creates nothing | UNIQUE idempotency key |

## 2. Numeric model (SPEC-N)

- **Money:** signed 64-bit integer cents (1/100 rupee). Column suffix `_minor`.
- **Quantity:** signed integer thousandths of the item's base unit (`qty_milli`). A selling unit allows 0 to 3 decimals; entry beyond that is rejected.
- **Cost:** `cost_e4` is the cost of one whole base unit in cents multiplied by 10,000. Rs 180.00 per kg is 180,000,000.
- **Percentages:** basis points; 5% is 500.
- **Calculation:** in C# `decimal`; stored as integers. The database only sums values already rounded; it never multiplies two stored numbers.
- **Rounding:** one function, half away from zero, applied only at: line gross, percentage discounts, cost per base unit from a purchase cost, weighted-average cost, movement value, return value pro-rating, and the optional bill-rounding line. Nowhere else.
- **Overflow:** checked arithmetic is always on; an overflow is a failure.
- **Conversion validity:** `qty_base_milli = qty_unit_milli x factor_milli / 1000`. If the result is not a whole number of thousandths, reject the entry with a clear message.
- **Line gross:** `qty_unit_milli x price_minor / 1000`, rounded to cents.

**Vector N-1:** 2.350 kg at Rs 250.00/kg: 2,350 x 25,000 / 1,000 = 58,750 cents = Rs 587.50.

Spike S-3 stress-tests these scales; if it overrules them, update this section before any schema is built [S].

## 3. Catalogue and units (SPEC-U)

A product has sellable items (a simple product has one; each variant is one). A sellable item has one base unit and several item units (purchase and selling). Each item unit has a conversion factor to the base unit and, for selling units, a price. Barcodes attach to an item unit.

| Item | Base unit | Purchase unit | Selling units |
|---|---|---|---|
| White rice | kg | Sack = 50 kg | kg (3 decimals); 5 kg bag (0 decimals) |
| Cement | bag | Bag = 1 | bag (0 decimals) |
| Electrical cable | metre | Roll = 90 m | metre (2 decimals); roll (0 decimals) |
| Nails | kg | Carton = 25 kg | kg (3 decimals); 0.5 kg packet (0 decimals) |
| USB charger | piece | Box = 20 pieces | piece (0 decimals) |

1. Exactly one base unit per sellable item. It cannot change once any movement exists.
2. Factors are positive and stored in thousandths of the base unit (a 50 kg sack in a kg-based item is 50,000).
3. Conversion factors cannot be edited once the unit appears on any document; add a new unit instead.
4. At least one selling unit, exactly one default.
5. SKU is unique. A manufacturer barcode may match several item units (warn when entered; the cashier chooses at scan time). A shop barcode is unique.
6. Price changes keep history and need the owner PIN. Old documents are unaffected.
7. Items and units are deactivated, never deleted, once referenced by any document.
8. Names exist in English with an optional Sinhala name; receipts fall back to English when the Sinhala name is empty.

## 4. Inventory and weighted-average cost (SPEC-C)

Each sellable item has state `on_hand_milli` and `avg_cost_e4`. Every stock change is an append-only movement; the state is updated in the same transaction.

| Movement | Quantity | Cost used | Effect on average cost |
|---|---|---|---|
| Opening stock, Receipt | + | The receipt's cost per base unit | Blended; if on-hand was zero or negative, becomes the receipt cost |
| Sale | - | Current average, copied onto the sale line | Unchanged |
| Return, restocked | + | The original sale line's cost | Blended, same rule as a receipt |
| Manual adjustment | +/- | Current average | Unchanged |
| Receipt reversal | - | The original receipt's cost | Inverse formula below |

- **Cost per base unit from a receipt:** purchase cost per purchase unit in cents, divided by the unit's factor in base units, times 10,000, rounded.
- **Blended average:** `(on_hand x average + received x cost) / (on_hand + received)`, rounded. When `on_hand <= 0`, the new average is the incoming cost.
- **Receipt reversal:** removes its quantity at its recorded cost and recomputes `(on_hand x average - quantity x cost) / (on_hand - quantity)` when the result stays positive; otherwise the average is unchanged. Exact only if no later receipt intervened; otherwise the audit row says it is approximate.
- An item whose average is 0 is flagged "cost unknown" on reports.
- Inventory valuation sums `round(on_hand x average)` over items with positive on-hand; negative items are listed separately.
- Gross profit is revenue minus copied line costs and is always labelled an estimate.

**Vector C-1 (white rice, base unit kg):**

1. Receive 2 sacks at Rs 9,000 per sack: Rs 180.00 per kg; on-hand 0, so average = 180.00; on-hand 100.000 kg.
2. Sell 2.350 kg: the line copies cost 180.00; cost value Rs 423.00 (42,300 cents); on-hand 97.650; average unchanged.
3. Receive 1 sack at Rs 9,500 (Rs 190.00 per kg): average = (97.650 x 180 + 50 x 190) / 147.650 = 183.3864 (stored 183,386,387); on-hand 147.650.
4. Sell 150.000 kg: on-hand becomes -2.350 (allowed with a warning); the line copies 183.3864.
5. Receive 50 kg at Rs 192.00 per kg: on-hand before was negative, so average = 192.00; on-hand 47.650. The earlier sale keeps cost 183.3864.

## 5. Pricing, discounts and totals (SPEC-P)

The domain layer computes, in this order, and never trusts totals from the screen:

1. Line gross from quantity and unit price (or an owner-authorized one-off price).
2. Line discount, percentage or fixed, not above the gross.
3. Line net = gross - line discount.
4. Bill discount, percentage of the sum of line nets or fixed, not above that sum.
5. Allocation: each line receives `floor(bill discount x line net / sum of line nets)`; remaining cents all go to the line with the largest net (ties: earliest line). Allocations are stored per line.
6. Line final net = line net - allocated bill discount.
7. Total = sum of line final nets, plus an optional rounding line to the nearest rupee when enabled (off by default). Payable = total.
8. A line or bill discount above the owner-set ceiling (default 5% of its base) needs the owner PIN. A total below zero is impossible; selling below average cost warns.

**Vector P-1:** Line A gross Rs 1,000.00; line B gross Rs 500.00 with a 10% line discount (Rs 50.00); line C gross Rs 250.00. Line nets 1,000.00, 450.00, 250.00; sum 1,700.00. Fixed bill discount Rs 100.00 (10,000 cents): A 5,882, B 2,647, C 1,470, sum 9,999, so the missing cent goes to A, making 5,883. Final nets: A Rs 941.17, B Rs 423.53, C Rs 235.30; total Rs 1,600.00.

## 6. Sales (SPEC-S)

A cart is a draft: not a financial record, may be held, autosaved and deleted, no stock effect. A completed sale is immutable. There is no "cancelled" sale state; cancellation is a separate reversal document.

**Completion transaction**, one database transaction with the write lock taken at the start (INV-01):

1. Check the idempotency key; if the sale exists, return it and stop.
2. Check a cash session is open, the clock guard passes, and credit sales have a customer.
3. Re-validate every line: item and unit active, quantity positive and convertible, price equal to the catalogue price or an owner-authorized override, discount within the ceiling or owner-authorized.
4. Recompute totals with SPEC-P and compare with what the screen sent; any mismatch rejects the sale.
5. Take the next receipt number from the counter row.
6. Insert the sale, its lines (copying price, discounts, net and the item's current average cost) and its payments.
7. Insert one SALE movement per line and update the stock cache; selling beyond on-hand sets a negative-stock flag on the line.
8. For a credit portion insert a CREDIT_SALE ledger entry for this invoice; for a cash portion insert a SALE_CASH cash entry equal to tendered minus change.
9. Insert audit rows for the sale and for any price override, high discount or negative-stock acknowledgement.
10. Commit. Only then queue a print job.

Any failure rolls back, keeps the cart on screen and reuses the same idempotency key on retry. The key is created when the payment screen opens.

- **Receipt numbers:** separate series for sales, credit notes, repayments and opening-balance invoices; configurable prefix plus zero-padded counter.
- **Held sales and autosave:** rows in a drafts table holding the cart as JSON; deletable; not financial. Closing a cash session is blocked while held drafts exist. On startup offer to restore an autosaved cart.
- **Concurrency:** one process and one writer; the Pay button is disabled until the commit result returns.

## 7. Returns and cancellations (SPEC-R)

One document type `return` with kind PARTIAL or CANCELLATION. It references a completed sale, always needs the owner PIN and a reason, and never modifies the sale. A cancellation returns everything not yet returned and is rejected if nothing remains.

**Value of a return** for each line, with `net` = the line's final net, `sold` = quantity sold, `before` = quantity already returned:

`value = round(net x (before + now) / sold) - round(net x before / sold)`

The running total reaches the line's net exactly when the last unit comes back.

**Receivable-first split (D-01).** Let R be the total return value and O the invoice's outstanding amount.

- `reduction = min(R, O)`: a RETURN_REDUCTION ledger entry on that invoice.
- `cash refund = R - reduction`: a REFUND cash entry in the open session.
- **Guard (INV-07):** the cash refund may not exceed cash actually received against the invoice (cash portion plus repayments allocated to it minus earlier cash refunds). If a prior write-off makes it exceed that, reject the return with an explanation.

**Stock.** A restocked line writes a RETURN movement at the original line cost and blends the average. A line marked "damaged, do not restock" writes no movement; its cost value is stored on the return line as a loss. The credit note prints with its own number.

**Vectors:**

- **R-1** Mixed invoice Rs 10,000 = Rs 4,000 cash + Rs 6,000 credit, nothing repaid. Return worth Rs 3,000: reduction 3,000, cash refund 0. Return worth Rs 8,000: reduction 6,000, cash refund 2,000.
- **R-2** Same invoice after the customer repaid Rs 2,000 (outstanding 4,000). Return worth Rs 8,000: reduction 4,000, cash refund 4,000.
- **R-3** Cash-only invoice, return worth Rs 500: reduction 0, cash refund 500.
- **R-4** Discounted line B (5 units, final net 42,353 cents). Returning 1 unit is worth 8,471; a second unit is worth 8,470; after the fifth unit the running total is exactly 42,353.

## 8. Customer credit ledger (SPEC-L)

The ledger is append-only and every entry belongs to an invoice. Customer balance is the sum of the customer's entries; invoice outstanding is the sum of that invoice's entries.

| Entry type | Sign | Created by |
|---|---|---|
| CREDIT_SALE | + | Sale completion, for the credit portion |
| OPENING_BALANCE | + | Go-live import: one legacy invoice per customer, no lines, no stock effect |
| REPAYMENT | - | A repayment, one entry per invoice it settles |
| RETURN_REDUCTION | - | A return or cancellation |
| WRITE_OFF | - | Owner-authorized, with reason, targeting one invoice |
| ADJUSTMENT | +/- | Owner-authorized, with reason, targeting one invoice |

1. An invoice's outstanding never goes below zero; a trigger rejects any entry that would do so.
2. A repayment is cash only, with its own document and number. Its amount may not exceed the customer's total outstanding.
3. Automatic allocation goes oldest invoice first by completion date, then by number, filling each before the next. Manual allocation lets the user pick invoices and amounts that sum to the repayment.
4. The repayment document, its ledger entries and its REPAYMENT cash entry commit together.
5. Customers with a non-zero balance cannot be deactivated.
6. A statement lists, for a period, the opening balance, each invoice, repayment, reduction and adjustment in sequence order, and the closing balance. Ageing buckets (0 to 30, 31 to 60, 61+ days) use the invoice date.

**Vector L-1:** legacy balance Rs 1,500 (dated earliest), invoice 101 Rs 3,000 outstanding, invoice 105 Rs 5,000 outstanding. Repayment Rs 6,000 settles the legacy balance (1,500), invoice 101 (3,000) and Rs 1,500 of invoice 105. Rs 3,500 remains on invoice 105, which is also the customer's total balance.

## 9. Cash sessions (SPEC-H)

**Lifecycle:** OPEN to CLOSED, once. A partial unique index allows only one OPEN session. Opening cash is prefilled from the previous counted close and a difference is flagged. Closing records counted cash and is blocked while held drafts exist.

| Cash entry type | Sign | Source |
|---|---|---|
| SALE_CASH | + | Cash retained from a sale: tendered minus change |
| REPAYMENT | + | A credit repayment |
| CASH_IN | + | Owner-authorized, with reason |
| REFUND | - | The cash part of a return |
| CASH_OUT | - | Owner-authorized, with reason |

**Expected closing cash** = opening + sum of the session's cash entries. Credit amounts never produce an entry. Shortage or excess is `counted - expected`, stored on the closed session and shown in the reconciliation report; it is not a ledger posting. A refund belongs to the session that pays it out. A session open longer than the configured limit (default 24 hours) raises a warning.

**Vector H-1:** Opening Rs 10,000. Cash sale Rs 2,000 (customer hands over 2,500, change 500): +2,000. Mixed sale Rs 3,000 with Rs 1,000 cash and Rs 2,000 credit: +1,000. Repayment +1,500. Refund -800. Cash-out -4,000. Cash-in +500. Expected closing = 10,200. Counted 10,150, so the shortage is Rs 50.

## 10. Audit records (SPEC-A)

Every sensitive action here writes an append-only audit row in the same transaction: time, sequence number, event type, entity, operator, counter user if selected, owner-authorized flag, and before and after values. The event list and authorization matrix are in `SECURITY.md`.

## 11. Choices approved for this part (Gate 2)

1. Quantities in thousandths of a base unit, 0 to 3 decimals per selling unit; costs in 1/10,000 cent.
2. Receipt reversal uses the inverse-average formula, approximate when a later receipt intervened.
3. A return that would pay out more cash than was received is rejected.
4. Cancellation is allowed at any time, always owner-authorized, and is the same mechanism as a full return.
5. Each customer's legacy balance is one invoice dated at go-live unless the owner supplies a date.
6. Sale totals are tax-inclusive; tax columns are reserved and unused in R1.
7. Cash and credit are columns on the sale, not a payments table.
