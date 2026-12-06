# T-006: Spike S-3: numerics and scaled-integer round trip

## 1. Ticket ID and title

T-006: Spike S-3: numerics and scaled-integer round trip

## 2. Business objective

Confirm that the chosen number scales never drift or overflow on realistic and awkward shop data, before the database schema is built on them.

## 3. Technical context

`DOMAIN_RULES.md` sections 2 to 5 (SPEC-N, SPEC-U, SPEC-C, SPEC-P); `TESTING_STRATEGY.md` section 5 (S-3); INV-14.

## 4. Functional requirements

1. A throwaway prototype in `spikes/S3-Numerics/` that stores money in cents, quantity in thousandths and cost in 1/10,000 cent as integers, calculates in `decimal`, and round-trips values through SQLite.
2. Property-based tests (FsCheck) over at least one million random cases for: unit conversion validity, line gross, percentage discounts, bill-discount allocation (allocations always sum to the bill discount), weighted-average replay versus incremental updates, and return pro-rating (the running total equals the line net exactly).
3. Edge cases: 50 kg sack sold in 0.25 kg steps; 0.001 quantities; very large and very small costs; negative stock; maximum realistic quantities and amounts against 64-bit limits.
4. Write `docs/spikes/S-3.md` listing any case that breaks an invariant, the largest values reached, and a recommendation: keep the scales or change them.

## 5. Scope

The prototype, the property tests and the report.

## 6. Explicit exclusions

No production types (T-020 builds them), no schema, no migrations.

## 7. Dependencies

T-001.

## 8. Expected modules and files

`spikes/S3-Numerics/*`; `docs/spikes/S-3.md`.

## 9. Implementation guidance

Use the rounding rule in `DOMAIN_RULES.md`: half away from zero, only at the listed points. Log counterexamples with the seed. If a scale looks wrong, say what value would be safer and why.

## 10. Database changes

None (a scratch database only).

## 11. Acceptance criteria

- [ ] The report states pass or fail for S-3, with the number of cases run and the seeds.
- [ ] Every invariant above holds, or each counterexample is documented with a proposed fix.
- [ ] The report states whether `DOMAIN_RULES.md` section 2 needs to change.

## 12. Unit-test requirements

The property tests are the tests.

## 13. Integration-test requirements

The SQLite round trip.

## 14. Other test requirements

None.

## 15. Security considerations

None.

## 16. Failure-handling requirements

Overflow must fail loudly (checked arithmetic), never wrap.

## 17. Documentation updates

Applied in T-012.

## 18. Completion conditions

Meets `docs/DEFINITION_OF_DONE.md`; the report is committed.
