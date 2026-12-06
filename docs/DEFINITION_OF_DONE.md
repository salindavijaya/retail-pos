# Definition of Done

A ticket is done only when every applicable item is true. The owner checks them during review. "Applicable" is decided by the ticket, not by the implementer.

## Always

- [ ] The ticket's acceptance criteria are met, and nothing outside its scope was changed.
- [ ] The pull request is small, linked to its issue and uses the template.
- [ ] Code follows `CODING_STANDARDS.md`; build, analyzers and format checks pass.
- [ ] Required tests were written and actually ran; results and commands are in the pull request. No test was deleted, skipped or weakened to pass.
- [ ] Known gaps, failures and open questions are listed honestly.
- [ ] Documentation affected by the change is updated in the same pull request, including `REQUIREMENTS_TRACEABILITY.md` rows.

## For code that touches money, stock, credit, cash or returns

- [ ] The relevant golden vectors in `DOMAIN_RULES.md` exist as tests with the exact numbers.
- [ ] Property-based tests cover random histories; every integration scenario ends by running the reconciler with no violation.
- [ ] Money and quantity use the domain types and integer storage; no floating-point money; rounding only at the listed points.
- [ ] One use case is one transaction; failure injection at each step leaves no partial state; idempotency is tested.
- [ ] Posted tables are never updated or deleted; triggers are exercised in tests.
- [ ] Unit tests alone are not accepted as completion.

## For security-relevant changes

- [ ] The authorization check and the audit row exist and have tests.
- [ ] No secrets, PINs, keys or full phone numbers in logs, diagnostics or exports.

## For hardware, backup, installer or migration changes

- [ ] The relevant spike or protocol in `HARDWARE_INTEGRATION.md`, `BACKUP_AND_RECOVERY.md` or `DEPLOYMENT_GUIDE.md` was run, with evidence (notes, logs or photos) on the pull request.
- [ ] Failure handling is implemented and tested (device missing, partial copy, failed migration).

## For user-visible changes

- [ ] English and Sinhala strings exist in resource files; no hard-coded text.
- [ ] Works by touch, mouse and keyboard; touch targets at least 48 px.
- [ ] Messages say what happened, what the app did and what to do next.
