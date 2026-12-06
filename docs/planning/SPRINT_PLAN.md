# Sprint plan

**Purpose:** the order of work from an empty repository to a shop-ready release, how each sprint runs, and what must be true to leave it. **Status:** accepted at Gate 3 (4 Dec 2026, by default). The full ticket list is `BACKLOG.md`; the first 19 tickets are fully detailed in `tickets/`.

## 1. Principles

1. **Risk first.** Hardware and numeric unknowns (printer, scanner, Windows 10 laptop, durability, backup size) are tested in Sprint 0, before design items marked [S] are built on.
2. **Core before screens.** Pure rules, then database, then services with scenario tests, then screens. Money correctness is proven before anyone can click Pay.
3. **One ticket at a time to Copilot,** each small enough to review in one sitting. Independent spikes and documentation can run in parallel.
4. **Every sprint ends with something demonstrable** and a green reconciler.
5. **Just-in-time detail.** Tickets are refined one sprint ahead with the 18-part template, because earlier detail would go stale as spikes report.
6. **No R2 work before R1 acceptance.**

## 2. Milestones

| Milestone | Sprints | Exit criteria |
|---|---|---|
| M0 Foundations and spikes | 0 | Repository, CI and rules in place; spike reports S-1 to S-8 committed; design documents updated; owner approves any changed decision |
| M1 Domain and data foundation | 1, 2 | All pure rules pass their golden vectors and property tests; schema, triggers, migrations, unit of work and reconciler exist |
| M2 Business engine | 3 to 6 | Security core, catalogue, inventory, cash, customers, sales, returns and credit work at service level; acceptance scenarios 1 to 13 pass as automated tests ending with a clean reconciler |
| M3 Counter ready | 7, 8 | A cashier can sell, pay, hold, recall, return, take repayments, close the day and print receipts on the shop laptop with real hardware |
| M4 Safety net | 9, 10 | Full and incremental backups, replication, pruning, restore, recovery sheet and import work; a restore on a second PC is demonstrated |
| M5 Reports and operations | 11, 12 | All required reports, statements and labels; first-run wizard, installer, diagnostics, update preparation and rollback |
| M6 Hardening and go-live | 13 | Acceptance, crash, performance, soak and security campaigns pass; go-live data loaded; release candidate approved at Gate 4 |

```mermaid
flowchart LR
  M0["M0 Spikes"] --> M1["M1 Domain and data"] --> M2["M2 Business engine"] --> M3["M3 Counter ready"] --> M4["M4 Safety net"] --> M5["M5 Reports and operations"] --> M6["M6 Go-live"]
```

## 3. Sprints

Sprint length is two weeks. **Dates are not committed**: velocity is unknown, so the plan is re-estimated after Sprint 1 and again at each sprint start. Sizes: S about a day of work plus review, M two to three days, L four to five days. The R1 backlog has 99 tickets (19 S, 52 M, 28 L).

| Sprint | Goal | Milestone |
|---|---|---|
| 0 | Foundations and spikes | M0 |
| 1 | Domain core | M1 |
| 2 | Persistence foundation | M1 |
| 3 | Security core, catalogue and barcodes | M2 |
| 4 | Inventory, receiving, cash and customers | M2 |
| 5 | Sales engine and UI shell | M2 |
| 6 | Returns, credit and printing core | M2 |
| 7 | Checkout UI, receipts and scanner | M3 |
| 8 | Back-office screens | M3 |
| 9 | Backup engine | M4 |
| 10 | Backup operations and import | M4 |
| 11 | Reports and labels | M5 |
| 12 | Operations: wizard, diagnostics, installer, updates | M5 |
| 13 | Hardening and release | M6 |

If Sprint 0 spikes report early, Sprint 1 can start while the hardware-dependent spikes finish, because Sprint 1 is pure code.

## 4. How a sprint runs

1. **Refine (during the previous sprint):** the owner and Claude expand the next sprint's tickets with the template and check dependencies.
2. **Plan:** confirm the order, create the issues (see section 6), and decide which hardware sessions are needed and when.
3. **Run:** assign one issue at a time to Copilot; review and merge manually; update `REQUIREMENTS_TRACEABILITY.md` with each merge.
4. **Review:** demonstrate the sprint goal; run the reconciler on the sprint's scenarios; update `RISK_REGISTER.md`.
5. **Retrospective:** record throughput, defects found in review, and any rule that was unclear; fix the documents.

## 5. Hardware sessions the owner must plan

- **Sprint 0:** the shop laptop, receipt printer, scanner and a USB drive for spikes S-1, S-2, S-4, S-5, S-6, S-7, S-8, and a second PC for the restore test.
- **Sprint 6 and 7:** printing and scanning against real hardware.
- **Sprint 10:** a restore on a second PC from the recovery sheet.
- **Sprint 13:** acceptance, crash and power-off campaigns, the soak run and the go-live data load.

## 6. Creating the GitHub issues

`create-issues.ps1` reads `ticket-meta.csv` and the files in `tickets/`, then creates labels, milestones and one issue per ticket using the GitHub CLI. It is a **dry run unless you pass `-Apply`**, and it skips issues that already exist. It has not been tested against your account, so read the dry-run output first. Run it from inside the cloned repository after `gh auth login`.

Assign issues to Copilot by hand, one at a time.

## 7. Ticket readiness

A ticket is ready when it follows the 18-part template, names its requirement IDs and the documents Copilot must read, states its exclusions, has acceptance criteria and the exact tests required, and has all dependencies merged.

## 8. Risks to the plan

- **Spikes fail or hardware is unavailable:** the fallback for each spike is in `TESTING_STRATEGY.md` section 5; Sprint 1 can proceed meanwhile.
- **Review load on the owner:** about eight pull requests a sprint. Review in fixed slots and let Claude help prepare review notes.
- **Copilot defects in financial logic:** small tickets, golden vectors, property tests and the reconciler.
- **Screen volume:** about a third of the tickets are screens. Keep them thin and reuse the shell and dialogs from T-080.
- **The IRD secured-POS specification** (OPEN-07) may change R2 scope; R1 only keeps the seams.
- **One developer:** sprint scope is cut, not quality, when capacity is short.
