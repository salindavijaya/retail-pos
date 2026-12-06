# Getting started

**Purpose:** the practical steps to turn this workspace into a working GitHub project and start Sprint 0. Do them in order.

## 1. Create the repository and the `development` branch

1. Create a **private** GitHub repository (suggested name `pos`).
2. Unzip the workspace, open a terminal in the folder, then `git init`, `git add .`, `git commit -m "chore(repo): add engineering workspace"`, add the remote and push to `main`.
3. Create `development` from `main` (`git switch -c development`, `git push -u origin development`) and make it the **default branch** in the repository settings. Copilot starts from the default branch and reads its instructions and setup file from it, so everything it needs must be on `development`.
4. Open `.github/CODEOWNERS` and replace `OWNER-GITHUB-USERNAME` with your GitHub username, commit it to `development`.

## 2. Protect the branches and set merge rules

Create rulesets for `development` and `main` as described in `DEVELOPMENT_WORKFLOW.md` section 7: require a pull request, block force pushes and deletion, require conversation resolution, restrict merging to you. Start **without** the required status check, because the `build-test` job does not exist until T-002 is merged; add it as a required check right after. Choose zero required approvals (recommended) or a second GitHub account with one required approval. Do not require signed commits. In General settings allow squash merging only, with the default message set to the pull request title, so each ticket becomes one Conventional Commit.

## 3. Enable the Copilot coding agent and prepare its environment

1. **Plan and policy.** The coding agent is available on the Copilot Pro, Pro+, Business and Enterprise plans. On Business and Enterprise an administrator must enable it. It uses GitHub Actions minutes and Copilot premium requests, so check your allowance (Windows runner minutes cost more than Linux minutes). Check that it is not disabled for your repository (your Copilot settings page shows the feature).
2. **Setup-steps file.** Commit `.github/workflows/copilot-setup-steps.yml` to `development` (the default branch) yourself, before assigning anything. It installs the .NET 10 SDK in Copilot's environment. It uses a Windows runner because the product is a Windows app; current GitHub documentation says Windows 64-bit is supported for the agent (an older page says Linux only), so T-001 is also the test. If the first run shows Windows is not available, switch the file to `ubuntu-latest`: domain, application and SQLite tickets still work there, but anything that must run WPF or Windows printing has to be verified on your machine.
3. **What the agent cannot do.** It cannot touch your printer, scanner or laptop. For spike and hardware tickets it writes the tool, and you run it and collect the evidence.
4. **If you only have Copilot in your editor,** use agent mode instead: create a branch named `ticket/<id>-<title>`, paste the issue text as the task and open the pull request yourself. The rules, templates and review checklist are the same.

## 4. Create the issues

1. Install the GitHub CLI and run `gh auth login`.
2. In the repository folder run `.\docs\planning\create-issues.ps1` (a dry run) and read the output.
3. Run `.\docs\planning\create-issues.ps1 -Apply` to create labels, milestones and the 19 detailed issues. The script has not been tested against your account; stop and tell Claude if anything looks wrong.

## 5. Book the hardware session

Sprint 0 spikes need, in one place: the shop laptop (charger and battery), the receipt printer with its driver, the barcode scanner, a USB drive, a second PC, paper and a few real product barcodes. Hold-the-power-button tests (T-007) need the laptop for about an hour of repeated restarts.

## 6. Run Sprint 0

1. Assign **T-001** to Copilot using the prompt in `docs/COPILOT_PROMPTS.md`. Review it with the checklist in `DEVELOPMENT_WORKFLOW.md` section 8 and merge by hand.
2. Assign **T-002**. After you approve and run its workflow and merge it, add `build-test` as a required check.
3. Assign **T-003**, then the spikes **T-004 to T-011**. For each spike, Copilot writes the throwaway tool; you run it on the real hardware, collect the evidence and let Copilot or Claude draft the report. Commit the report in `docs/spikes/`.
4. When all reports are in, assign **T-012** and approve any changed decision.

## 7. Keep the documents true

Every merged pull request updates the matching rows in `REQUIREMENTS_TRACEABILITY.md`. After each sprint, review `RISK_REGISTER.md`. If a rule turns out wrong, add a dated entry to `DECISIONS.md` before changing code.
