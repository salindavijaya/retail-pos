# T-025: Credit allocation calculator

## 1. Ticket ID and title

T-025: Credit allocation calculator

## 2. Business objective

Apply a customer's cash repayment to the right invoices every time, without ever leaving a negative balance or an unexplained difference.

## 3. Technical context

`DOMAIN_RULES.md` section 8 (SPEC-L) and vector L-1; INV-05; FR-CUS-03 to FR-CUS-05.

## 4. Functional requirements

1. A pure function allocates a repayment across a customer's invoices oldest first by completion date, then by number, filling each invoice before moving to the next, and returns the amount applied to each.
2. A manual allocation validator checks that chosen amounts sum to the repayment, that no amount is above an invoice's outstanding, and that no amount is zero or negative.
3. A repayment above the customer's total outstanding is rejected with a typed reason.
4. Helper functions compute invoice outstanding from a list of ledger entries, customer balance from invoices, and ageing buckets (0 to 30, 31 to 60, 61 and more days) from invoice dates and a reference date.
5. An adjustment or write-off that would push an invoice's outstanding below zero is rejected.

## 5. Scope

The pure functions and their tests.

## 6. Explicit exclusions

No persistence, no ledger writing, no cash entries, no statements formatting.

## 7. Dependencies

T-020.

## 8. Expected modules and files

`src/Pos.Domain/Credit/*`; `tests/Pos.Domain.Tests/Credit/*`.

## 9. Implementation guidance

Take ledger entries as plain inputs so the same functions can serve the reconciler. Keep date handling to a reference date input, never the clock.

## 10. Database changes

None.

## 11. Acceptance criteria

- [ ] L-1: legacy balance 1,500 (earliest), invoice 101 outstanding 3,000, invoice 105 outstanding 5,000; repayment 6,000 settles 1,500, 3,000 and 1,500, leaving 3,500 on invoice 105 and total balance 3,500.
- [ ] Overpayment, zero amounts and over-allocation are rejected with reasons.
- [ ] Ageing buckets are correct at the boundaries (day 30, 31, 60, 61).

## 12. Unit-test requirements

Vector L-1; ties on the same date broken by number; exact settlement; partial settlement; manual allocation validation; ageing boundaries.

## 13. Integration-test requirements

None.

## 14. Other test requirements

Property tests: allocations sum to the repayment; no invoice goes below zero; customer balance equals the sum of invoice outstanding.

## 15. Security considerations

None.

## 16. Failure-handling requirements

Typed failures only.

## 17. Documentation updates

Traceability row for 2.9.

## 18. Completion conditions

Meets `docs/DEFINITION_OF_DONE.md`.
