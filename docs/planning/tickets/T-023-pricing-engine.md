# T-023: Pricing engine: discounts, allocation, rounding line

## 1. Ticket ID and title

T-023: Pricing engine: discounts, allocation, rounding line

## 2. Business objective

Compute every bill's totals exactly and the same way every time, so a discounted bill can later be partly returned to the cent.

## 3. Technical context

`DOMAIN_RULES.md` section 5 (SPEC-P) and vector P-1; D-03, D-12; FR-PRC-03 to FR-PRC-08.

## 4. Functional requirements

1. A pure engine takes lines (quantity in a unit, unit price, optional line discount as percentage or fixed amount) and an optional bill discount, and returns per-line gross, line discount, net, allocated bill discount, final net, and the bill totals.
2. Bill-discount allocation: `floor(bill discount x line net / sum of nets)` per line; all remaining cents go to the line with the largest net (ties: earliest line).
3. The optional bill rounding line rounds the total to the nearest rupee and is off by default; it is returned as a separate amount.
4. Rules: a line discount cannot exceed its gross; a bill discount cannot exceed the sum of nets; a total can never be negative.
5. Return flags (not decisions): whether any discount exceeds a given ceiling (so the caller can require the owner PIN), and whether any line is priced below a given cost.
6. The engine never reads the clock, a database or settings; the ceiling and costs are inputs.

## 5. Scope

The engine, its inputs and outputs, and tests.

## 6. Explicit exclusions

No authorization, no persistence, no UI, no receipt formatting.

## 7. Dependencies

T-020, T-021.

## 8. Expected modules and files

`src/Pos.Domain/Pricing/*`; `tests/Pos.Domain.Tests/Pricing/*`.

## 9. Implementation guidance

Follow the order of operations in `DOMAIN_RULES.md` exactly. Express allocation as its own function so the return calculator can reuse its results.

## 10. Database changes

None.

## 11. Acceptance criteria

- [ ] Vector P-1: nets 1,000.00, 450.00, 250.00; bill discount 10,000 cents allocates 5,883, 2,647, 1,470; final nets 941.17, 423.53, 235.30; total 1,600.00.
- [ ] Allocations always sum to the bill discount.
- [ ] Percentage discounts use basis points and round only at the listed point.
- [ ] A discount above a configured ceiling is flagged; below-cost sale is flagged.

## 12. Unit-test requirements

Vector P-1; fixed and percentage discounts on lines and bill; ties in the largest line; single-line bill; zero discount; discount equal to the full amount.

## 13. Integration-test requirements

None.

## 14. Other test requirements

Property tests: sum of allocations equals the discount; final nets sum to the total; no negative totals; result is independent of line order except for tie-breaking by earliest line.

## 15. Security considerations

The engine only flags authorization needs; enforcement is in the application layer.

## 16. Failure-handling requirements

Invalid combinations return typed failures.

## 17. Documentation updates

Traceability row for 2.6.

## 18. Completion conditions

Meets `docs/DEFINITION_OF_DONE.md`.
