# POS: offline-first retail point of sale for Sri Lankan shops

"POS" is the working name. This repository holds a Windows desktop point-of-sale product for small and medium retail shops in Sri Lanka. The first customer is a multi-category shop (groceries, electronic accessories, building and hardware materials). After a real deployment the product will be prepared for sale to other shops.

**Status (4 Dec 2026):** requirements baseline approved (Gate 0), architecture approved (Gate 1), system design approved (Gate 2, with hardware spikes moved into Sprint 0). The sprint plan and ticket backlog (`docs/planning/`) are accepted (Gate 3, by default), and the release-readiness criteria (`docs/RELEASE_READINESS.md`) await approval (Gate 4). Start with `docs/GETTING_STARTED.md`. **No application code exists yet.**

## Stack in one paragraph

.NET 10 (LTS) and WPF on Windows 10 22H2 and Windows 11; one process, a modular monolith; SQLite in WAL mode with synchronous=FULL; explicit SQL; money and quantities as scaled integers; English and Sinhala interface; ESC/POS receipt printing through the Windows spooler; encrypted full and incremental backups. Fully offline in R1.

## How the documents fit together

If two documents disagree, the one higher in this list wins, and the disagreement is a defect to report.

1. `DECISIONS.md`: dated decisions and ADRs. The latest dated decision wins.
2. `REQUIREMENTS.md` and `SRS.md`: what the product must do (business view and numbered requirements).
3. `DOMAIN_RULES.md` and `DATABASE_DESIGN.md`: the exact rules and schema for money, stock, credit, cash and returns, with test vectors.
4. `ARCHITECTURE.md`, `SECURITY.md`, `BACKUP_AND_RECOVERY.md`, `HARDWARE_INTEGRATION.md`: how the system is built.
5. `TESTING_STRATEGY.md`, `CODING_STANDARDS.md`, `DEVELOPMENT_WORKFLOW.md`, `docs/DEFINITION_OF_DONE.md`: how work is done and checked.
6. `DEPLOYMENT_GUIDE.md`, `RELEASE_CHECKLIST.md`: how it reaches a shop.
7. `RISK_REGISTER.md`, `REQUIREMENTS_TRACEABILITY.md`, `docs/planning/` (sprint plan, backlog, detailed tickets): tracking and planning.
8. `PROJECT_CHARTER.md`: why the project exists and how it is governed.

| Read this | When |
|---|---|
| `.github/copilot-instructions.md` | Always, before any task (GitHub Copilot) |
| `docs/COPILOT_PROMPTS.md` | When assigning a ticket to Copilot |
| `DOMAIN_RULES.md` | Any task touching money, stock, cost, discounts, credit, cash or returns |
| `DATABASE_DESIGN.md` | Any task touching tables, SQL, migrations or reports |
| `SECURITY.md` | Any task touching PINs, authorization, audit, logs or exports |
| `BACKUP_AND_RECOVERY.md` | Any task touching backup, restore, migrations or updates |
| `HARDWARE_INTEGRATION.md` | Any task touching printing, scanning, USB or the cash drawer |
| `TESTING_STRATEGY.md` | Every task (what tests are required) |

## Working agreement

Claude and the owner plan, decide and refine tickets. GitHub Copilot implements one ticket at a time on a feature branch and opens a pull request. The owner reviews and merges manually. Copilot never merges, never approves and never changes approved scope or architecture. See `DEVELOPMENT_WORKFLOW.md`.

## Build and run

Run these commands from the repository root on Windows:

```powershell
dotnet restore Pos.sln
dotnet build Pos.sln
dotnet test Pos.sln
```

For pull requests and pushes to `development` or `main`, the required GitHub Actions status check is `build-test`. Review workflow changes before selecting **Approve and run workflows** for a Copilot pull request.
