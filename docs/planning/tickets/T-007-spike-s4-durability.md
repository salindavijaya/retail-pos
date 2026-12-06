# T-007: Spike S-4: SQLite durability harness

## 1. Ticket ID and title

T-007: Spike S-4: SQLite durability harness

## 2. Business objective

Learn, on the shop laptop's own storage, whether a sale reported as saved survives a crash or a sudden power-off, because the shop has no UPS.

## 3. Technical context

`DECISIONS.md` ADR-002; `BACKUP_AND_RECOVERY.md` section 8; `TESTING_STRATEGY.md` sections 4 and 5 (S-4); NFR-DUR-01; R-01.

## 4. Functional requirements

1. A throwaway harness in `spikes/S4-Durability/` with a writer that runs small transactions (inserting rows shaped like sales and stock movements) against a SQLite database in WAL mode with `synchronous=FULL` and foreign keys on.
2. After each commit the writer records the transaction number in a separate acknowledgement log that is itself flushed to disk before the writer continues.
3. A verifier opens the database after a kill or power-off, runs the integrity check and confirms that every acknowledged transaction is present.
4. **Process kill test:** kill the writer at random moments at least 1,000 times automatically.
5. **Power-off test (owner steps):** with the harness running on the shop laptop, hold the power button to force a power-off, restart, run the verifier; repeat at least 20 times, with the charger connected and also with it removed if practical.
6. For comparison only, repeat the kill test with `synchronous=NORMAL` and report the difference.
7. Measure commit latency on the shop laptop's drive.
8. Write `docs/spikes/S-4.md` with the results, drive type and model, and a pass or fail.

## 5. Scope

The harness, the runs and the report.

## 6. Explicit exclusions

No production database code, no schema from `DATABASE_DESIGN.md`, no backup logic.

## 7. Dependencies

T-001.

## 8. Expected modules and files

`spikes/S4-Durability/*`; `docs/spikes/S-4.md`.

## 9. Implementation guidance

Never hold anything in memory that would hide a loss: the acknowledgement log is the source of truth for "reported saved". Record every anomaly with the run number. Be explicit that a pass is evidence, not a guarantee, because drives and USB bridges differ.

## 10. Database changes

None (scratch database only).

## 11. Acceptance criteria

- [ ] At least 1,000 automated kills and 20 hard power-offs were run and counted in the report.
- [ ] For every run, the database opens, the integrity check passes and no acknowledged transaction is missing, or each failure is documented.
- [ ] The report states pass or fail and the consequence for `DEPLOYMENT_GUIDE.md` (for example making a UPS a condition of sale).

## 12. Unit-test requirements

None.

## 13. Integration-test requirements

The harness itself.

## 14. Other test requirements

Manual protocol above.

## 15. Security considerations

Scratch data only.

## 16. Failure-handling requirements

Any lost acknowledged transaction is a critical finding: stop and report it immediately.

## 17. Documentation updates

Applied in T-012.

## 18. Completion conditions

Meets `docs/DEFINITION_OF_DONE.md`; the report is committed.
