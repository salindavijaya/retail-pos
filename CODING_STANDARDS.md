# Coding standards

**Purpose:** rules every pull request must follow. **Status:** approved at Gate 2 (4 Dec 2026); analyzer settings are created by the Sprint 0 foundation ticket. A reviewer rejects a pull request that breaks these, even if tests pass.

## 1. Language and projects

- C# on .NET 10, `net10.0-windows` for UI projects and `net10.0` elsewhere. Nullable reference types on; warnings as errors; analyzers on in every project.
- Follow the layout and dependency rule in `ARCHITECTURE.md`. An architecture test enforces it.
- Prefer small, explicit types. No clever abstractions. A new project, library or framework needs an ADR.

## 2. Money, quantity, cost

- Use the domain types for money, quantity and cost. **Never** use `float` or `double` for them; an analyzer rule bans both in domain and money code.
- Stored values are integers per `DOMAIN_RULES.md` section 2. Calculation uses `decimal`. Round only at the listed points, through the single central rounding function.
- Checked arithmetic is always on.
- Never compute money in SQL by multiplying stored values; sum already-rounded cents only.

## 3. Data access

- Explicit, parameterized SQL only. No string concatenation into SQL. No ORM change tracking.
- All SQL lives in `Pos.Infrastructure.Sqlite`. Domain and Application code never reference SQLite.
- One use case is one transaction through `IUnitOfWork`, opened with an immediate write lock. Never hold a transaction open across printing, user input or I/O.
- Posted tables are append-only. Never write an UPDATE or DELETE against them; triggers will refuse it and so will review.
- Schema changes are forward-only numbered migrations with tests.

## 4. Time, identity and randomness

- Time comes from `IClock`. Never call `DateTime.Now` or `DateTime.UtcNow` directly outside the clock implementation.
- Store UTC; display Asia/Colombo.
- Idempotency keys are GUIDs created when a payment or posting screen opens.
- Cryptography uses the .NET base library or a reviewed library. Never write your own.

## 5. Security and privacy

- Every use case that changes protected data calls `IAuthorizationService.Require(action)` first, using the matrix in `SECURITY.md`.
- Every sensitive action writes its audit row in the same transaction.
- Never log PINs, keys, recovery codes or full phone numbers. Mask phones to the last 3 digits.
- No network calls in R1. No listening ports.
- Treat file paths, imported data and device input as untrusted; validate before use.

## 6. UI and localization

- Screens are thin: no business rules, no SQL. They call application services.
- All user-visible text comes from resource files in English and Sinhala. No hard-coded strings.
- Bundled Sinhala font; touch targets at least 48 px; every action works by touch, mouse and keyboard.
- Messages say what happened, what the app did, and what to do next.

## 7. Errors and logging

- Expected business failures (rejected return, overpayment, insufficient authorization) return typed results; exceptions are for the unexpected.
- Never swallow exceptions. Log with a correlation id and no secrets. Show a plain message to the user.
- A failure inside a transaction rolls back; the user's input stays on screen.

## 8. Tests

- Follow `TESTING_STRATEGY.md`. Test names describe behaviour. One assertion theme per test.
- Property tests for money, stock, credit and cash code. Every integration scenario ends with the reconciler.

## 9. Style and hygiene

- Follow `.editorconfig` (created in Sprint 0). Format before committing.
- Banned APIs are listed per project in `BannedSymbols.txt` and enforced as errors by `Microsoft.CodeAnalysis.BannedApiAnalyzers`. Request an exception in a ticket with its justification and scope; only the owner may approve it before the relevant list is changed. Do not suppress the diagnostic in source.
- Comments explain why, not what. Remove dead code and unused usings.
- Commit messages follow Conventional Commits as set out in `DEVELOPMENT_WORKFLOW.md` section 4: `type(scope): imperative summary` of 72 characters or fewer, a body, and a `Refs #123` footer. One ticket is one commit in `development` (squash merge).
- No secrets, personal data or real shop data in the repository, tests or fixtures. Use synthetic data.
