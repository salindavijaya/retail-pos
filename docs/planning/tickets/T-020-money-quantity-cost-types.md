# T-020: Money, quantity and cost types with central rounding

## 1. Ticket ID and title

T-020: Money, quantity and cost types with central rounding

## 2. Business objective

Make it impossible to represent a shop's money, stock or cost with a floating-point number or to round it in an unplanned place, because every later rule depends on exact arithmetic.

## 3. Technical context

`DOMAIN_RULES.md` section 2 (SPEC-N), INV-14; `CODING_STANDARDS.md` section 2; `docs/spikes/S-3.md` (final scales); FR-INV-08.

## 4. Functional requirements

1. In Pos.Domain add value types for money (signed 64-bit cents), quantity (signed 64-bit thousandths of a base unit), cost (signed 64-bit, cents per base unit times 10,000) and basis points.
2. Arithmetic on these types uses checked arithmetic; an overflow throws a domain overflow exception and never wraps.
3. A single `Rounding` function rounds a `decimal` half away from zero to a requested scale. No other rounding exists in the code base.
4. Explicit conversions to and from `decimal` with documented scales. No implicit conversion from `float` or `double`; those types do not appear in the API.
5. Equality, ordering, zero, negation, addition and subtraction; multiplication and division only through named functions that state their rounding point.
6. Formatting is not part of this ticket (UI concern).

## 5. Scope

The value types, the rounding function and their tests.

## 6. Explicit exclusions

No unit conversion (T-021), no costing (T-022), no pricing (T-023), no database mapping, no parsing of user text.

## 7. Dependencies

T-001, T-003, T-012.

## 8. Expected modules and files

`src/Pos.Domain/Numerics/*`; `tests/Pos.Domain.Tests/Numerics/*`.

## 9. Implementation guidance

Keep the types small and boring. Use the scales confirmed in the S-3 report; if S-3 changed any, follow the report and the updated `DOMAIN_RULES.md`. Name each rounding point after the rule in `DOMAIN_RULES.md` section 2 so reviews can match them.

## 10. Database changes

None.

## 11. Acceptance criteria

- [ ] Vector N-1: 2.350 kg at Rs 250.00 per kg gives 58,750 cents.
- [ ] Rounding is half away from zero for positive and negative values, tested at the half boundary.
- [ ] Overflow at the 64-bit limits throws in every operation.
- [ ] The architecture and banned-API tests still pass; no `float` or `double` in Pos.Domain.

## 12. Unit-test requirements

Vector N-1; property tests: add then subtract returns the original, negation twice returns the original, ordering is consistent with `decimal`; boundary tests for rounding and overflow.

## 13. Integration-test requirements

None.

## 14. Other test requirements

None.

## 15. Security considerations

None.

## 16. Failure-handling requirements

Overflow and invalid scale throw typed domain exceptions with clear messages.

## 17. Documentation updates

`REQUIREMENTS_TRACEABILITY.md` rows for 2.4 and 2.6; `DOMAIN_RULES.md` only if the S-3 outcome changed a scale (already applied in T-012).

## 18. Completion conditions

Meets `docs/DEFINITION_OF_DONE.md`, including the property tests.
