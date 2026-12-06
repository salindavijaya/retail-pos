# Release readiness criteria

**Purpose:** the measurable conditions for installing a release at a shop, and for later selling it. Numbers marked (proposed) are my recommendations for the owner to confirm at Gate 4; numbers that come from approved requirements are marked with their IDs. The release checklist (`RELEASE_CHECKLIST.md`) is how evidence is collected. **Status:** drafted 4 Dec 2026, awaiting Gate 4 approval.

## 1. Defect severity

| Severity | Meaning | Examples |
|---|---|---|
| Critical | Wrong money, stock, credit or cash; lost or unrecoverable data; a backup that cannot be restored; a security bypass | A sale that posts the wrong total; a restored database that fails the reconciler; a PIN-protected action available without the PIN |
| High | A core workflow cannot be completed, or it needs a workaround that risks errors | Cannot complete a credit sale; receipt prints unreadable Sinhala; crash during checkout |
| Medium | A workaround exists and no money or data is at risk | A report column misaligned; a slow screen within 2x its target |
| Low | Cosmetic or wording | Spelling, spacing |

**Rule (approved):** no unresolved Critical or High defect at commercial release. For the first shop's go-live the same rule applies. Medium defects may ship only with a documented workaround and the owner's written acceptance (proposed: at most 5 open). Low defects are triaged.

## 2. Criteria

Every row needs evidence attached to the release record.

| Area | Measure | Threshold | Evidence |
|---|---|---|---|
| Automated tests | All unit, integration, reconciler and architecture suites | 100% pass on the release commit; none skipped or removed without a recorded reason | CI run link |
| Golden vectors | N-1, C-1, P-1, R-1 to R-4, L-1, H-1 | All exact | Test names in the CI log |
| Randomized histories | Property and scenario runs ending with the reconciler | At least 10,000 random histories of at least 500 operations each (proposed), zero reconciler violations | Run log with seeds |
| Business scenarios | The 17 scenarios in `TESTING_STRATEGY.md` section 6, on the shop laptop with real hardware | 17 of 17 pass | Signed scenario sheet with photos |
| Durability | Process kills and hard power-offs while the harness or the app is busy | At least 1,000 kills and 20 power-offs (S-4 plan); zero lost acknowledged transactions; zero integrity-check failures (NFR-DUR-01) | S-4 report and campaign log |
| Backup | Full, incremental, replication, pruning and safeguards | All backup tests pass; every damaged, truncated, reordered or wrongly keyed file is rejected | CI run link |
| Restore | Restore on a second PC from the recovery sheet only | Within 15 minutes from the local store and 30 minutes from a synced folder on the A-06 dataset (FR-BKP-11); reconciler clean; owner completes it unaided | Timed record, photo of the sheet |
| Loss window | Time to latest replicated backup with a USB drive attached | At most 1 hour; status screen shows warnings at 24 and 72 hours without off-device backup | Screenshots |
| Performance | Measured on the shop laptop at A-06 scale, 95th percentile | Scan to line 300 ms or less; search 300 ms or less; sale completion excluding printing 1 s or less; day report 5 s or less; monthly report 15 s or less (NFR-PERF-01) | Measurement log |
| Startup | Cold start to ready to sell after Windows login | At or under the NFR-REC-01 target (20 s provisional; set from S-1 timings) | Three recorded runs |
| Soak | 30 days of continuous operation without restart on the shop laptop or an equivalent | No crash, no unhandled exception in the log, memory growth under 10% after the first day, database growth within 10% of data volume | Soak log |
| Security | Authorization matrix, lockout, redaction, tamper tests | 100% of matrix rows tested; lockout survives restart; zero secrets found in logs, diagnostics or exports; modified backups rejected | CI run link, scan output |
| Offline | Network activity during a full trading day | Zero outbound connections in R1 (NFR-AVL-01) | Resource Monitor or firewall log |
| Hardware | Printer, scanner, touchscreen, keyboard and mouse, cash drawer if fitted | Sinhala receipt legible at the chosen size; every checked scan correct; all test-screen checks pass | Photos and test-screen log |
| Interface | Language and usability | Every UI string has an English and a Sinhala resource and the Sinhala has been reviewed by a native speaker; touch targets at least 48 px on all checkout screens; a sale is possible by keyboard alone and by touch alone | Review sheet |
| Installation | Clean install on Windows 10 22H2 (the shop laptop) and Windows 11, upgrade from the previous version, uninstall | Data preserved on uninstall; a failed migration is recovered automatically and the app reopens on the old data | Install record |
| Go-live data | Catalogue, stock and customer balances loaded | All imported rows reconcile; a random sample of 50 items matches the shelf count; 100% of customer balances match the paper book or each difference is explained (proposed) | Sample sheet |
| Parallel run | The shop trades on the new system alongside its old method | At least 5 trading days (proposed); each day's cash difference explained; no unexplained stock or balance difference | Daily sheets |
| Documentation | Deployment guide, owner quick-start in English and Sinhala, recovery sheet instructions | Reviewed by the owner; the owner runs an ordinary day using only them | Review note |
| Risk and decisions | Register and decision log | Every open item in `DECISIONS.md` and `RISK_REGISTER.md` has an owner and a note; no risk marked Open that blocks release | Review note |

## 3. Go and no-go

1. Collect the evidence in the release record.
2. Hold a go or no-go review with the owner: walk through each row, red or green.
3. Any Critical or High defect, any failed Restore, Durability or Business scenario row, or any missing evidence is a **no-go**.
4. On go: tag the release commit, build the installer, publish the SHA-256, keep the previous installer, take and verify a backup, install, and run the first-week check-ins.

## 4. Commercial release (additional, later)

Everything above on a clean machine that is not the first shop's, plus: a signed installer and update packages (R2), a tested licence file and transfer, remote support tooling, the Sinhala manual and training, and a written statement of the tax position (the IRD secured-POS specification status, OPEN-07) before selling to any VAT-registered shop.

## 5. Choices to confirm at Gate 4

1. The numeric thresholds marked (proposed): 10,000 histories, 5 open medium defects, 10% soak growth, 50-item sample, 5-day parallel run.
2. That the parallel run is mandatory before the old method is stopped.
3. That a failed restore test on a second PC blocks release even if everything else passes.
