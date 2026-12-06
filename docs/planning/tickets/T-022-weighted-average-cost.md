# T-022: Weighted-average cost calculator

## 1. Ticket ID and title

T-022: Weighted-average cost calculator

## 2. Business objective

Give the owner a reliable running cost for every item, including through negative stock, returns and corrected receipts, so profit estimates can be trusted.

## 3. Technical context

`DOMAIN_RULES.md` section 4 (SPEC-C) and vector C-1; D-06, D-07; FR-INV-03, FR-INV-04, FR-PUR-03.

## 4. Functional requirements

1. A pure function computes cost per base unit from a purchase cost per purchase unit and the unit's factor, rounded once at the specified point.
2. A pure function blends the average on a receipt, an opening-stock movement or a restocked return: `(on_hand x average + received x cost) / (on_hand + received)`, and when on-hand was zero or negative the new average is the incoming cost.
3. Sales and manual adjustments leave the average unchanged and report the average to copy onto the line or movement.
4. Receipt reversal uses the inverse formula when the result stays positive, otherwise leaves the average unchanged, and reports whether the result is exact or approximate.
5. A replay function folds an ordered list of movements into `(on_hand, average)`; it is the reference implementation the reconciler will use.
6. An item with average 0 is flagged "cost unknown".

## 5. Scope

The calculator functions and their tests.

## 6. Explicit exclusions

No persistence, no stock levels cache, no services (T-052).

## 7. Dependencies

T-020, T-021.

## 8. Expected modules and files

`src/Pos.Domain/Costing/*`; `tests/Pos.Domain.Tests/Costing/*`.

## 9. Implementation guidance

Use `decimal` for the calculation and round only through the central function at the named points. Guard divide-by-zero and negative denominators explicitly.

## 10. Database changes

None.

## 11. Acceptance criteria

- [ ] Vector C-1, steps 1 to 5, reproduces exactly: Rs 180.00, then cost value 42,300 cents, then average 183.3864 stored as 183,386,387, then on-hand -2.350, then average 192.00 and on-hand 47.650.
- [ ] Return restocking blends at the original line cost.
- [ ] Reversal exact and approximate cases are reported correctly.
- [ ] The replay of any movement list equals applying the movements one by one.

## 12. Unit-test requirements

Vector C-1 (all five steps); edge cases: zero on-hand, negative on-hand, receiving into negative stock that stays negative, zero cost, reversal that would make on-hand zero.

## 13. Integration-test requirements

None.

## 14. Other test requirements

Property tests: replay equals incremental; average never negative; blending is bounded by the old average and the incoming cost.

## 15. Security considerations

None.

## 16. Failure-handling requirements

Invalid inputs return typed failures; no division by zero.

## 17. Documentation updates

Traceability rows for 2.4 and 2.7.

## 18. Completion conditions

Meets `docs/DEFINITION_OF_DONE.md`.
