# T-002: CI workflow: build, test, format

## 1. Ticket ID and title

T-002: CI workflow: build, test, format

## 2. Business objective

Make every pull request prove that it builds, passes its tests and is formatted, so the owner reviews evidence and not promises.

## 3. Technical context

`DEVELOPMENT_WORKFLOW.md` section 7 (required status checks, and the fact that workflows do not run automatically on Copilot pushes); `CODING_STANDARDS.md` section 9; `TESTING_STRATEGY.md` section 7.

## 4. Functional requirements

1. A GitHub Actions workflow `.github/workflows/ci.yml` runs on pull requests targeting `development` or `main`, and on pushes to those two branches.
2. One job named `build-test` on a Windows runner: check out, set up .NET from `global.json`, restore, build in Release, run all tests with a TRX logger, and run `dotnet format --verify-no-changes`.
3. Upload the test results as a workflow artifact.
4. The workflow's token has read-only repository permissions and uses no secrets.

## 5. Scope

The one workflow file and the README note about the required check name.

## 6. Explicit exclusions

No release, signing, deployment, publishing or coverage gates. No third-party actions beyond the first-party checkout, setup-dotnet and upload-artifact actions. No scheduled runs.

## 7. Dependencies

T-001.

## 8. Expected modules and files

`.github/workflows/ci.yml`; README or `DEVELOPMENT_WORKFLOW.md` note.

## 9. Implementation guidance

Pin actions to a full version tag or commit SHA. Keep the file short and readable. Explain in the pull request how the owner approves and runs the workflow, because GitHub does not run workflows automatically on Copilot's pushes.

## 10. Database changes

None.

## 11. Acceptance criteria

- [ ] After the owner clicks "Approve and run workflows", the job `build-test` passes on this pull request.
- [ ] The pull request links a run in which a deliberately failing test made the job fail (the test is then removed and not merged).
- [ ] The job name is exactly `build-test` so it can be set as a required check.

## 12. Unit-test requirements

None.

## 13. Integration-test requirements

None.

## 14. Other test requirements

Evidence of the failing run described above.

## 15. Security considerations

Read-only token, no secrets, no write access, no `pull_request_target`. Treat any change under `.github/workflows/` as security-sensitive during review.

## 16. Failure-handling requirements

A failing build, test or format check fails the job.

## 17. Documentation updates

`DEVELOPMENT_WORKFLOW.md`: record the required check name.

## 18. Completion conditions

Meets `docs/DEFINITION_OF_DONE.md`.
