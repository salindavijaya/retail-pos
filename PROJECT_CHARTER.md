# Project charter

## Purpose

Build a reliable, maintainable and commercially viable offline-first POS for small and medium retail shops in Sri Lanka. Quality of requirements, design, tests and review matters more than the speed of the first screen.

## Business context

- First customer: one physical multi-category shop, one Windows 10 laptop, one counter, one shared operator login plus a separate owner PIN.
- Route to market: deploy and validate at the first shop, collect feedback, fix and improve, then prepare for sale to other shops as a one-time licence (subscriptions must not be ruled out later).
- Must never depend on the internet or a licence server to process sales.

## Success criteria

1. The first shop runs its daily trading on the product for a sustained period with no unresolved critical or high-severity defects.
2. A backup is restored on a second PC from the recovery sheet, within the restore time targets, before production release (mandatory).
3. Money, stock, credit and cash reconcile: the reconciler reports no violations on the shop's real data and on randomized test histories.
4. A Sinhala receipt prints legibly on the shop's printer.
5. The owner can run an ordinary day (open, sell, return, repay, close, back up) without vendor help.

## Scope

R1 (first-shop go-live) and R2 (commercial release) are defined in `REQUIREMENTS.md` and `SRS.md`. Exclusions are listed there and may not be added without a dated decision in `DECISIONS.md`.

## Roles

| Role | Who | Responsibilities |
|---|---|---|
| Product owner and reviewer | The owner (project lead) | Requirements, approvals at each gate, reviews and merges every pull request |
| Planning and architecture partner | Claude | Requirements, design, ADRs, ticket refinement, review support, defect analysis |
| Implementer | GitHub Copilot | Implements one assigned ticket per branch, writes tests, reports honestly |

## Gates

| Gate | What is approved | Status |
|---|---|---|
| 0 | Requirements baseline | Passed 2 Dec 2026 |
| 1 | Architecture and technology | Passed 2 Dec 2026 (.NET 10 with WPF, SQLite; items 2 to 5 accepted as recommended) |
| 2 | System design and database | Passed 4 Dec 2026; hardware spikes S-1 to S-8 moved into Sprint 0, and items marked [S] stay provisional until they report |
| 3 | Sprint plan and ticket backlog | Passed 4 Dec 2026 by default (`docs/planning/`); owner's Copilot access still to be confirmed |
| 4 | Release-readiness criteria | Drafted 4 Dec 2026 (`docs/RELEASE_READINESS.md`); awaiting approval |

## Constraints

Offline operation; Windows 10 22H2 laptop with an i5 and 8 GB RAM (storage type unknown); 80mm USB ESC/POS printer and USB HID scanner (models unknown); no UPS at the first shop; a single developer using Copilot; Sinhala and English.

## Principal risks

See `RISK_REGISTER.md`. The largest are data loss without a UPS, Sinhala receipt quality on the real printer, accounting errors in returns and credit, go-live data readiness, and an unpublished Sri Lankan secured-POS specification for VAT-registered customers.
