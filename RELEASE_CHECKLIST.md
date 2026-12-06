# Release checklist

**Purpose:** the checks that must pass before a build is installed at a shop. **Status:** draft, finalized at Gate 4. The measurable thresholds behind each item are in `docs/RELEASE_READINESS.md`. Tick every item with evidence (a link, log or photo). A release with any unchecked critical item does not ship.

## Before the release candidate

- [ ] All tickets for the release are merged into `development` and each met the Definition of Done.
- [ ] `development` was merged into `main` by pull request after the checklist passed, and the release commit on `main` is tagged.
- [ ] No unresolved critical or high-severity defect; medium defects are triaged with owner agreement.
- [ ] `DECISIONS.md`, `SRS.md`, `DOMAIN_RULES.md`, `DATABASE_DESIGN.md` and `REQUIREMENTS_TRACEABILITY.md` match what was built.
- [ ] `RISK_REGISTER.md` reviewed; any new risk recorded.
- [ ] Version number, release notes and database schema version recorded.

## Automated evidence

- [ ] Build, unit, integration, architecture and reconciler tests pass on the release commit.
- [ ] Golden vectors N-1, C-1, P-1, R-1 to R-4, L-1 and H-1 pass.
- [ ] Migration tests pass from empty and from every released fixture; a failed migration recovers automatically.
- [ ] Authorization matrix tests all pass; trigger tests pass; no secrets found in logs, diagnostics or exports.
- [ ] Backup tests pass (full, incremental, truncation, reorder, wrong key, old and new schema).

## On the shop laptop with real hardware

- [ ] All 17 business acceptance scenarios pass (`TESTING_STRATEGY.md` section 6).
- [ ] Sinhala receipt legible on the shop printer; English receipt correct; reprint marked COPY.
- [ ] Scanner, touchscreen, keyboard and mouse operation verified; drawer verified if fitted.
- [ ] Crash and power-off tests passed (at least 20 hard power-offs): database opens, integrity passes, no reported-saved sale missing.
- [ ] **A backup was restored on a second PC from the recovery sheet within the target. (Mandatory.)**
- [ ] Owner followed the recovery sheet unaided.
- [ ] 30-day soak run completed with no unbounded memory or database growth.
- [ ] Performance targets measured and recorded (NFR-PERF-01, NFR-REC-01).

## Installation and data

- [ ] Installer built from the release commit; SHA-256 published and verified.
- [ ] Install, upgrade from the previous version, and uninstall with data kept all verified.
- [ ] Go-live data imported and spot-checked against shelf and paper book; reconciler clean on the real data.
- [ ] First backup taken and a restore test done on the shop's real data.
- [ ] Backup destinations configured; at least one off-device destination working; off-site route explained to the owner.

## Deployment guide

- [ ] Windows version, CPU generation and update path checked and recorded.
- [ ] Power protection discussed; the residual risks in `DEPLOYMENT_GUIDE.md` section 9 stated to the owner.
- [ ] Disk encryption status recorded. Antivirus and USB advice given.
- [ ] Recovery sheet printed, confirmed readable and stored away from the computer.

## Sign-off

- [ ] Owner has reviewed the evidence and approved release.
- [ ] Rollback plan agreed: previous installer kept; pre-update backup verified.

## After release

- [ ] First-week check-in: backup status, reconciler, defects log.
- [ ] Defects and feedback triaged into tickets.
