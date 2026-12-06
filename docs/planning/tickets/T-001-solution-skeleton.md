# T-001: Solution skeleton and build settings

## 1. Ticket ID and title

T-001: Solution skeleton and build settings

## 2. Business objective

Give every later ticket a defined place to live and the same build rules from the first commit, so reviews are about behaviour and not about setup.

## 3. Technical context

`ARCHITECTURE.md` sections 1 and 2 (layout and dependency rule); `CODING_STANDARDS.md` sections 1 and 9; ADR-001 and ADR-010 in `DECISIONS.md`; NFR-MNT-01.

## 4. Functional requirements

1. Create `Pos.sln` with the projects in `ARCHITECTURE.md` section 2: Pos.Domain, Pos.Application, Pos.Infrastructure.Sqlite, Pos.Infrastructure.Printing, Pos.Infrastructure.Backup, Pos.Infrastructure.Hardware, Pos.UI, and test projects Pos.Domain.Tests, Pos.Integration.Tests, Pos.Reconciler.Tests, Pos.Architecture.Tests.
2. Project references follow the dependency rule exactly: UI depends on Application; Application on Domain; each Infrastructure project on Application; Domain on nothing; test projects on what they test.
3. `global.json` pins the .NET 10 SDK. `Directory.Build.props` sets the target framework (`net10.0`, and `net10.0-windows` for Pos.UI), nullable reference types on, warnings as errors and the standard .NET analyzers. `Directory.Packages.props` holds central package versions. Add `.editorconfig` and a .NET `.gitignore`.
4. Every test project contains one trivial passing test that proves the runner works.
5. The README "Build and run" section states the exact commands to restore, build and test.

## 5. Scope

The solution, project files, build settings, placeholder tests and the README section.

## 6. Explicit exclusions

No business code or types. No libraries beyond the test frameworks (xUnit, FsCheck, the test SDK) and analyzers. No CI (T-002). No architecture tests or banned-API rules (T-003). The WPF project contains only what is needed to compile.

## 7. Dependencies

None.

## 8. Expected modules and files

Repository root files; `src/*`; `tests/*`.

## 9. Implementation guidance

Prefer the simplest settings that satisfy the rule. Record the exact SDK version in `global.json`. Keep every package version in `Directory.Packages.props`. Describe any decision you had to make in the pull request.

## 10. Database changes

None.

## 11. Acceptance criteria

- [ ] On a clean Windows checkout, `dotnet build` and `dotnet test` succeed with warnings treated as errors.
- [ ] The output of `dotnet list reference` for each project is in the pull request and matches the dependency rule.
- [ ] The README commands were run exactly as written.
- [ ] No business code exists.

## 12. Unit-test requirements

One placeholder test per test project.

## 13. Integration-test requirements

None.

## 14. Other test requirements

The owner runs the commands on the shop laptop as a first check that the .NET 10 SDK installs and builds there (record the result in the pull request).

## 15. Security considerations

No secrets in the repository. `.gitignore` excludes build output and any local data folder.

## 16. Failure-handling requirements

Not applicable.

## 17. Documentation updates

README "Build and run".

## 18. Completion conditions

Meets `docs/DEFINITION_OF_DONE.md`. The pull request lists any gap honestly.
