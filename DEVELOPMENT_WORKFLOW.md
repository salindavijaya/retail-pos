# Development workflow

**Purpose:** how work moves from an idea to a merged change, who does what, and the rules that cannot be bypassed. **Status:** approved at Gate 2 (4 Dec 2026); finalized with the sprint plan at Gate 3.

## 1. Roles

- **Owner (project lead):** maintains requirements, approves gates and ADRs, reviews every pull request, merges manually.
- **Claude (planning partner):** helps maintain requirements, drafts ADRs and tickets, answers technical questions, reviews defects and progress.
- **GitHub Copilot:** reads the instructions and the assigned ticket, implements only that ticket, writes tests, runs the required checks, reports honestly, and opens a pull request.

## 2. Mandatory rules

1. Copilot never merges its own pull requests.
2. Human approval is never bypassed.
3. Nothing is pushed directly to the protected `main` or `development` branches.
4. Scope is never silently expanded. A ticket's exclusions are binding.
5. Approved architecture changes only through a proposed ADR and the owner's approval.
6. Tests are never removed to make a build pass.
7. Tests are never reported as successful unless they actually ran successfully.
8. Unit tests alone never complete a business-critical feature.
9. Incomplete work and known defects are reported honestly in the pull request.
10. Pull requests stay small, reviewable and linked to one issue.

## 3. Ticket life cycle

1. **Ready:** the ticket follows the implementation-ticket template, names its requirements and documents, and has acceptance criteria and test requirements. Dependencies are merged.
2. **Assigned:** one ticket at a time goes to Copilot (coding agent or IDE agent mode).
3. **Implementation:** a feature branch named `ticket/<id>-<short-title>` created from `development`. Copilot reads `.github/copilot-instructions.md` and every document the ticket references before writing code.
4. **Checks:** Copilot runs the required build, tests, analyzers and the reconciler, and records the output.
5. **Pull request:** against `development`, from the template, titled as a Conventional Commit, linked to the issue, with evidence.
6. **Review:** the owner reviews the diff, the tests and the evidence against the ticket's acceptance criteria and the Definition of Done. Changes are requested with comments.
7. **Merge:** the owner squash-merges manually. The issue closes.
8. **If blocked or unclear:** Copilot stops and comments on the issue. It does not guess a financial rule.

## 4. Branches, commits and merging

- **Branches:** `main` holds released code only. `development` is the integration branch and the repository's **default branch**: Copilot starts from it, opens its pull requests against it, and reads the repository instructions and its setup file from it. Work happens on `ticket/<id>-<short-title>` branches created from `development`.
- **One ticket, one commit in history.** Copilot aims for a single commit per ticket. Because the coding agent may make several commits while it works, the owner **squash-merges** every ticket pull request, with the squash message defaulting to the pull request title. History on `development` therefore has exactly one Conventional Commit per ticket.
- **Conventional Commits** (version 1.0.0): `<type>(<scope>): <imperative summary, 72 characters or fewer>`, a blank line, a body saying what and why and what was not done, a blank line, then a footer `Refs #<issue>`. Types: `feat`, `fix`, `test`, `docs`, `refactor`, `perf`, `build`, `ci`, `chore`, `revert`. Scopes: `domain`, `application`, `sqlite`, `ui`, `printing`, `hardware`, `backup`, `security`, `import`, `reports`, `installer`, `spikes`, `docs`, `repo`. A `!` after the scope or a `BREAKING CHANGE:` footer marks an incompatible change. The pull request title is the commit subject.
- **Releases:** when a milestone or release candidate is ready, the owner opens a pull request from `development` to `main`, merges it with a merge commit after the release checklist passes, and tags `main`.

## 5. Changing scope, requirements or architecture

- **Requirement or rule change:** a dated entry in `DECISIONS.md`, then the affected documents and traceability are updated in the same pull request or an earlier docs-only one.
- **Architecture change:** a proposed ADR in `DECISIONS.md` with alternatives and consequences; approved by the owner before any code changes.
- **New feature or exclusion removed:** the business justification, the owner's approval and a decision entry first.

## 6. Defects

Report with the bug template: steps, expected, actual, version, evidence. Fix with a failing test first. A defect in money, stock, credit, cash or backup is high severity until proven otherwise.

## 7. Recommended GitHub settings

Use repository rulesets (or classic branch protection) on **both** `development` and `main`. Set `development` as the default branch. In General settings allow only squash merging for ticket pull requests and set the default squash message to the pull request title.

For `development`:

- Require a pull request before merging; block direct pushes, force pushes and branch deletion.
- Require the `build-test` status check to pass (Release build, tests and format verification) and require the branch to be up to date.
- Require conversation resolution before merging.
- Add `CODEOWNERS` so the owner is automatically requested as reviewer.
- Restrict who can merge to the owner.
- Do not require signed commits: Copilot's commits are not signed, so the rule would force rewriting its history.

For `main`: require a pull request (only from `development`), block force pushes and deletion, restrict merging to the owner, and require the same status checks.

**Copilot-specific facts that shape these settings:**

- Copilot cannot mark its pull requests "Ready for review", cannot approve and cannot merge.
- If branch protection requires pull request approvals and you assigned the issue to Copilot, your own approval does not count toward the required number; someone else must approve. For a solo owner this means one of two choices: require **zero** approvals and rely on the owner reviewing and merging by hand (still no bypass, because only the owner can merge), or add a second GitHub account for a trusted reviewer and require **one** approval. The recommended default for the first shop is the zero-approval ruleset plus required checks plus owner-only merge.
- GitHub Actions workflows do not run automatically when Copilot pushes; click "Approve and run workflows" after inspecting the change, and look hardest at any change under `.github/workflows/`.
- Copilot only responds to comments from people with write access, and works on one pull request per task.
- Copilot's environment is defined by `.github/workflows/copilot-setup-steps.yml` on the default branch. Only a human changes it; treat any change under `.github/workflows/` as security-sensitive.

## 8. Review checklist

- Does it do exactly what the ticket says and nothing more?
- Do the numbers in the tests match `DOMAIN_RULES.md`?
- Is every money path integer-scaled and rounded only at the listed points?
- One transaction per use case; audit and authorization present?
- No UPDATE or DELETE on posted tables; no new floating-point money; no secrets in logs?
- Are tests real (they fail if the code is wrong), and did they actually run?
- Are documentation, decisions and traceability updated?

## 9. Documentation sync

A pull request that changes behaviour updates the relevant document in the same pull request. `REQUIREMENTS_TRACEABILITY.md` gets the ticket and test references. Documents that disagree are a defect.
