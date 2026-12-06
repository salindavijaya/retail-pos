# T-011: Spike S-5: backup snapshot, encryption and restore prototype

## 1. Ticket ID and title

T-011: Spike S-5: backup snapshot, encryption and restore prototype

## 2. Business objective

Prove that the planned backup design is fast enough, small enough and usable by the owner before the real backup engine is built.

## 3. Technical context

`BACKUP_AND_RECOVERY.md` sections 1, 2, 7 and 8; ADR-004; FR-BKP-03, FR-BKP-11; `TESTING_STRATEGY.md` section 5 (S-5).

## 4. Functional requirements

1. A generator in `spikes/S5-BackupRestore/` that creates a synthetic SQLite database at the A-06 scale (20,000 items, 500 bills a day over several years, 3,000 customers) with realistic proportions.
2. A prototype that takes a snapshot with SQLite's online backup API while a writer keeps inserting, compresses it and encrypts it with the design in `BACKUP_AND_RECOVERY.md` section 2 (ECDH P-256, HKDF-SHA256, AES-256-GCM in frames), writes it as a `.part` file and renames it.
3. A restore prototype that decrypts and reconstructs the database from the file and a private key.
4. An incremental prototype that exports rows above a sequence number from the append-only tables plus the small mutable tables, and an apply step that restores a full plus incrementals.
5. A recovery key encoding as a QR code and checksummed character groups; print one sheet.
6. **Owner steps:** time the full backup, the incremental and the restore on the shop laptop and on a second PC; restore from the printed sheet by retyping the groups and by scanning the QR code; report whether it was understandable.
7. Measure sizes (raw, compressed, encrypted) at one, three and five years of data and an hour's incremental.
8. Write `docs/spikes/S-5.md` with results and a pass or fail against the S-5 criteria.

## 5. Scope

The generator, the prototypes, the measurements and the report.

## 6. Explicit exclusions

No production backup code (T-100 to T-108), no destinations or USB logic, no scheduling.

## 7. Dependencies

T-006.

## 8. Expected modules and files

`spikes/S5-BackupRestore/*`; `docs/spikes/S-5.md`.

## 9. Implementation guidance

Use only the .NET base library for the cryptography. Verify that a truncated, reordered or wrongly keyed file fails to decrypt. Compare the restored database with the source using a checksum of the data.

## 10. Database changes

None (synthetic database only).

## 11. Acceptance criteria

- [ ] Restore of the A-06 dataset completes within 15 minutes on the shop laptop from a local file, and the time is recorded.
- [ ] Restored data matches the source; tampered files fail.
- [ ] The incremental size and time for an hour of activity are recorded, and the full-plus-incremental restore reproduces the source.
- [ ] The owner restored from the printed sheet unaided, or the confusion points are listed.
- [ ] The report states pass or fail and whether B-1 (full plus incremental) still stands.

## 12. Unit-test requirements

None.

## 13. Integration-test requirements

The prototype round trips.

## 14. Other test requirements

Manual protocol above.

## 15. Security considerations

Synthetic data only; keys in the spike are test keys and are discarded.

## 16. Failure-handling requirements

Report any case where decryption succeeds on a damaged file.

## 17. Documentation updates

Applied in T-012.

## 18. Completion conditions

Meets `docs/DEFINITION_OF_DONE.md`; the report is committed.
