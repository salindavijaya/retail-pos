# Instructions for GitHub Copilot

You are implementing an offline-first Windows point-of-sale product for small shops in Sri Lanka (working name "POS"). It handles real money, stock and customer credit, so correctness matters more than speed. You implement **one assigned ticket at a time**. The owner reviews and merges. Follow these instructions and the documents they point to. If they conflict with a ticket, stop and ask on the issue.

## Read before writing any code

1. The assigned ticket, completely, including its exclusions.
2. Every document the ticket references.
3. By area, always: money, stock, cost, discounts, credit, cash or returns: `DOMAIN_RULES.md`. Tables, SQL or migrations: `DATABASE_DESIGN.md`. PINs, authorization, audit, logs: `SECURITY.md`. Backup, restore, updates: `BACKUP_AND_RECOVERY.md`. Printing, scanner, USB, drawer: `HARDWARE_INTEGRATION.md`. Tests: `TESTING_STRATEGY.md`. Style and structure: `CODING_STANDARDS.md` and `ARCHITECTURE.md`.
4. `DECISIONS.md`. If two documents disagree, the one listed first in `README.md` wins and you report the disagreement.

## Stack

C# on .NET 10 (LTS), WPF, SQLite (WAL, synchronous=FULL) behind repository interfaces, explicit parameterized SQL, xUnit and FsCheck. Windows 10 22H2 and Windows 11. Fully offline in R1: no network calls, no listening ports.

## Non-negotiable rules

1. **Money, quantity and cost are scaled integers** (cents, thousandths of a base unit, cost in 1/10,000 cent). Calculate in `decimal`. Never use `float` or `double` for them. Round only at the points listed in `DOMAIN_RULES.md`, through the single rounding function.
2. **Posted records are immutable.** Never write UPDATE or DELETE against sales, lines, returns, repayments, receipts, stock movements, ledger entries, cash entries or audit rows. Corrections are new reversal documents.
3. **One use case is one database transaction.** A sale and all its effects commit together or not at all. Never hold a transaction open across printing, user input or other I/O. Printing happens after commit.
4. **Authorization and audit:** call `IAuthorizationService.Require(action)` per the matrix in `SECURITY.md`; write the audit row in the same transaction.
5. **No secrets in logs or exports:** never log PINs, keys, recovery codes or full phone numbers.
6. **Time from `IClock`.** Never call `DateTime.Now` or `DateTime.UtcNow` directly.
7. **Layers:** Domain has no I/O; Application owns interfaces; Infrastructure implements them; UI is thin and contains no business rules. Do not break the dependency rule.
8. **No hard-coded user-visible text.** Use resource files (English and Sinhala).
9. **Do not guess financial rules.** If a rule is missing or unclear, stop and comment on the issue.

## Scope discipline

- Implement only what the ticket says. Do not refactor unrelated code, add features, add libraries or change approved architecture. Propose an ADR in the issue instead.
- Do not touch `.github/workflows/` unless the ticket says so.
- Excluded from the product (never add): multiple counters or branches, supplier payments and credit, purchase returns, stocktaking, expiry and batch tracking, low-stock alerts, tax calculation in R1, accounting or ERP, non-cash payment providers, weighing-scale integration, Tamil.

## Tests and evidence

- Write the tests the ticket requires, together with the code. Every golden vector in `DOMAIN_RULES.md` that your change touches must exist as a test with the exact numbers.
- Money, stock, credit and cash code needs property-based tests; every integration scenario ends by running the reconciler.
- Never delete, skip or weaken a test to make a build pass. If a test looks wrong, say so in the pull request.
- Run the build, tests and analyzers. **Report only what actually ran and what it actually returned.** If something did not run or failed, say so plainly.

## Git conventions

- Branch from `development` and name the branch `ticket/<ticket-id>-<short-title>`. Open the pull request against `development`, never `main`.
- Aim for **one commit for the whole ticket**. Use Conventional Commits: `<type>(<scope>): <imperative summary, 72 characters or fewer>`, a blank line, a body saying what and why and what you did not do, a blank line, then `Refs #<issue>`. Types: feat, fix, test, docs, refactor, perf, build, ci, chore, revert. Scopes: domain, application, sqlite, ui, printing, hardware, backup, security, import, reports, installer, spikes, docs, repo. Use `!` or a `BREAKING CHANGE:` footer only for incompatible changes.
- The pull request title is the commit subject. The owner squash-merges, so say honestly in the pull request if you made more than one commit.
- Work on one ticket only. Before starting, check the ticket's dependencies are merged into `development`; if not, stop and comment on the issue.

## Pull request

Use the pull request template. Link the issue. Keep it small. List what you did not do and any known defects. Do not mark the pull request ready for review if checks fail without saying why. You cannot merge or approve your own work, and must not try to.

## Data and safety

Use synthetic data only. Never commit real shop data, secrets or personal information.
