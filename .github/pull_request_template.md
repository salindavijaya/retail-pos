## Linked issue

Closes #

## What changed and why

<!-- A few sentences. Reference requirement IDs (FR-...) and document sections. -->

## Scope check

- [ ] The base branch is `development` and the title is a Conventional Commit (`type(scope): summary`).
- [ ] The ticket's dependencies were already merged into `development`.
- [ ] Only the ticket's scope is implemented; its exclusions were respected.
- [ ] No new library, no architecture change (or an ADR was approved first: link it).
- [ ] No change under `.github/workflows/` (or the ticket required it).

## Tests actually run

| Command | Result | Notes |
|---|---|---|
| | | |

- [ ] Golden vectors touched by this change exist as tests with the exact numbers.
- [ ] Integration scenarios end with the reconciler: result ______
- [ ] Failure injection and idempotency tested where the ticket requires it.
- Tests skipped or failing, and why (write "none" only if true):

## Business-critical check (money, stock, credit, cash, returns)

- [ ] Integer-scaled money; no floating point; rounding only at the listed points.
- [ ] One transaction per use case; no UPDATE or DELETE on posted tables.
- [ ] Authorization check and audit row present, with tests.
- [ ] Unit tests are not the only evidence.

## Security and privacy

- [ ] No secrets, PINs, keys, recovery codes or full phone numbers in logs, diagnostics, tests or fixtures.

## Documentation

- [ ] Affected documents updated in this pull request.
- [ ] `REQUIREMENTS_TRACEABILITY.md` rows updated.

## Hardware or manual evidence

<!-- Photos, logs, notes for printer, scanner, backup, installer, migration work. -->

## Known gaps, defects and open questions

<!-- Be honest. -->
