# T-003: Architecture tests and banned-API rules

## 1. Ticket ID and title

T-003: Architecture tests and banned-API rules

## 2. Business objective

Make the most dangerous mistakes (floating-point money, hidden clocks, SQL in the wrong layer, accidental network calls) impossible to merge, because they would corrupt a shop's money or break the offline promise.

## 3. Technical context

`ARCHITECTURE.md` section 1 (dependency rule); `CODING_STANDARDS.md` sections 2 to 5; invariants INV-02 and INV-14 in `DOMAIN_RULES.md`; NFR-AVL-01.

## 4. Functional requirements

1. **Dependency tests** in Pos.Architecture.Tests: Domain references no other project; Application references only Domain; each Infrastructure project references Application and Domain but not UI; UI references Application and Domain only; nothing references UI.
2. **Banned symbols** (use a banned-API analyzer with per-project lists): `DateTime.Now`, `DateTime.UtcNow`, `DateTimeOffset.Now` and `DateTimeOffset.UtcNow` banned in Domain, Application and UI; `float`, `double`, `System.Single` and `System.Double` banned in Domain and Application; `HttpClient`, `WebClient` and socket types banned in every project (R1 makes no network calls).
3. **SQL location test:** only Pos.Infrastructure.Sqlite may reference the SQLite package. The test must be generic so it applies once the package is added.
4. **Posted-table scan:** a source-scan test fails if SQL text containing UPDATE or DELETE against a posted table (list in `DATABASE_DESIGN.md` section 3, "Immutability") appears outside migration files. Use an allow-list file for the migration trigger definitions.

## 5. Scope

The tests, analyzer configuration and ban lists.

## 6. Explicit exclusions

No production types, no `IClock` (T-038), no database code. Do not weaken a rule to make it pass; where a rule cannot apply yet, make it vacuously true and say so.

## 7. Dependencies

T-001.

## 8. Expected modules and files

`tests/Pos.Architecture.Tests/*`; `BannedSymbols.txt` files per project; `Directory.Build.props` analyzer settings.

## 9. Implementation guidance

Prefer well-known analyzer packages over custom analyzers. Keep failure messages explicit about which rule and why. Document the allow-list process in the file header.

## 10. Database changes

None.

## 11. Acceptance criteria

- [ ] Each rule has a test or analyzer that fails when violated.
- [ ] The pull request shows, for each rule, the failing output from a temporary violation that was not committed.
- [ ] The full build and tests pass without the temporary violations.

## 12. Unit-test requirements

The architecture tests are the tests.

## 13. Integration-test requirements

None.

## 14. Other test requirements

None.

## 15. Security considerations

The network ban and the posted-table scan protect the offline and immutability guarantees; changes to ban lists need explicit owner approval.

## 16. Failure-handling requirements

Violations fail the build with a message naming the rule.

## 17. Documentation updates

`CODING_STANDARDS.md`: list where the ban lists live and how to request an exception.

## 18. Completion conditions

Meets `docs/DEFINITION_OF_DONE.md`.
