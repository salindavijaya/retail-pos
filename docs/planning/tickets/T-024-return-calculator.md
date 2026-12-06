# T-024: Return value and receivable-first split calculator

## 1. Ticket ID and title

T-024: Return value and receivable-first split calculator

## 2. Business objective

Make returns on discounted, credit and mixed invoices pay out the right amount of cash and reduce the right amount of debt, to the cent.

## 3. Technical context

`DOMAIN_RULES.md` section 7 (SPEC-R) and vectors R-1 to R-4; D-01, D-02, D-07; INV-06, INV-07; FR-RET-02, FR-RET-05, FR-RET-06.

## 4. Functional requirements

1. A pure function computes a line's return value: `round(net x (before + now) / sold) - round(net x before / sold)`, rejecting a return that exceeds the quantity remaining.
2. The running total reaches the line's net exactly when the last unit is returned.
3. A pure function applies the receivable-first split to a total return value R and an invoice's outstanding O: `reduction = min(R, O)` and `cash refund = R - reduction`.
4. A guard rejects a return when the cash refund would exceed cash actually received against the invoice (cash portion plus repayments allocated to it minus earlier cash refunds), with a typed reason.
5. A cancellation helper returns the remaining quantity of every line and fails if nothing remains.
6. A damaged line produces a loss amount (quantity times original cost) and no stock effect; a restocked line produces a stock effect at the original cost.

## 5. Scope

The calculator functions and tests.

## 6. Explicit exclusions

No persistence, no ledger or cash entries, no authorization, no UI.

## 7. Dependencies

T-020.

## 8. Expected modules and files

`src/Pos.Domain/Returns/*`; `tests/Pos.Domain.Tests/Returns/*`.

## 9. Implementation guidance

Return result types with enough detail for the later service to build ledger and cash entries without recalculating. Keep the guard separate and testable.

## 10. Database changes

None.

## 11. Acceptance criteria

- [ ] R-1: Rs 10,000 invoice (4,000 cash + 6,000 credit, nothing repaid): return 3,000 gives reduction 3,000 and cash 0; return 8,000 gives reduction 6,000 and cash 2,000.
- [ ] R-2: after Rs 2,000 repaid (outstanding 4,000), return 8,000 gives reduction 4,000 and cash 4,000.
- [ ] R-3: cash-only invoice, return 500 gives cash 500.
- [ ] R-4: line final net 42,353 for 5 units: first unit 8,471, second 8,470, and the five-unit total is exactly 42,353.
- [ ] A return whose cash refund would exceed cash received is rejected with a reason.

## 12. Unit-test requirements

Vectors R-1 to R-4; over-return; repeated partial returns; cancellation after partial returns; write-off scenario that triggers the guard; damaged versus restocked lines.

## 13. Integration-test requirements

None.

## 14. Other test requirements

Property tests: for random lines and return sequences the sum of values never exceeds the net and equals it when everything returns; cash refund never exceeds cash received.

## 15. Security considerations

None (authorization is enforced by the return service in T-070).

## 16. Failure-handling requirements

Typed failures only.

## 17. Documentation updates

Traceability row for 2.11.

## 18. Completion conditions

Meets `docs/DEFINITION_OF_DONE.md`.
