# T-021: Unit conversion and decimals rules

## 1. Ticket ID and title

T-021: Unit conversion and decimals rules

## 2. Business objective

Let the shop sell rice by the kilogram from sacks, cable by the metre from rolls and cement by the bag, with every quantity converted exactly and refused when it cannot be.

## 3. Technical context

`DOMAIN_RULES.md` section 2 (conversion validity) and section 3 (SPEC-U); FR-CAT-03, FR-CAT-04.

## 4. Functional requirements

1. A pure function converts a quantity entered in a unit (thousandths) to base-unit thousandths using the unit's factor (thousandths of the base unit): `qty_base = qty_unit x factor / 1000`.
2. If the result is not a whole number of thousandths the function returns a typed failure with a clear reason; it never rounds.
3. A unit definition carries `decimals_allowed` (0 to 3); a quantity with more decimals is rejected.
4. Quantities must be positive for sales and receipts; zero and negative are rejected where the caller says so.
5. Provide the reverse conversion for display (base units to a unit) that states when it is not exact.

## 5. Scope

The conversion functions, the unit and factor value types, and their tests.

## 6. Explicit exclusions

No catalogue service, no database, no price calculation, no UI parsing.

## 7. Dependencies

T-020.

## 8. Expected modules and files

`src/Pos.Domain/Units/*`; `tests/Pos.Domain.Tests/Units/*`.

## 9. Implementation guidance

Return result types rather than throwing for expected failures. Use the examples in `DOMAIN_RULES.md` section 3 as test data (rice, cement, cable, nails, charger).

## 10. Database changes

None.

## 11. Acceptance criteria

- [ ] A 50 kg sack in a kg-based item is factor 50,000 and converts exactly.
- [ ] A 0.25 kg step on a kg-based item converts exactly; 0.0005 kg is rejected.
- [ ] A selling unit with 0 decimals rejects 1.5.
- [ ] Rejections carry a reason usable in a message.

## 12. Unit-test requirements

The cases above plus property tests: any accepted conversion round-trips exactly; any rejected one fails for the stated reason.

## 13. Integration-test requirements

None.

## 14. Other test requirements

None.

## 15. Security considerations

None.

## 16. Failure-handling requirements

Typed failures only; no exception for ordinary invalid input.

## 17. Documentation updates

Traceability rows for 2.3 and 2.4.

## 18. Completion conditions

Meets `docs/DEFINITION_OF_DONE.md`.
