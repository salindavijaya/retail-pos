# T-010: Spike S-7: installer build, upgrade and uninstall

## 1. Ticket ID and title

T-010: Spike S-7: installer build, upgrade and uninstall

## 2. Business objective

Confirm that the planned installer approach installs per user, upgrades cleanly, uninstalls without touching business data, and behaves on the shop's Windows 10 laptop.

## 3. Technical context

`DECISIONS.md` ADR-008; `DEPLOYMENT_GUIDE.md` sections 4 and 7; FR-INS-01, FR-INS-02, FR-INS-09, FR-UPD-01; B-8.

## 4. Functional requirements

1. Package a tiny self-contained .NET 10 WPF app (the S-1 spike app is acceptable) with Velopack, producing an installer and an update package for version 1 and version 2.
2. The app creates a data folder under `%ProgramData%` and writes a marker file there.
3. **Owner steps on the shop laptop** as a standard user: install v1; confirm the shortcut and optional start at login; upgrade to v2; confirm the data marker survives; uninstall; confirm the data folder remains unless explicitly removed; note any SmartScreen or antivirus warning and its wording.
4. Test what happens when the installer is interrupted, and when the app is running during an upgrade.
5. Check that the standard user can write to the `%ProgramData%` data folder after install.
6. Write `docs/spikes/S-7.md` with results and a recommendation (Velopack, Inno Setup or MSIX).

## 5. Scope

The packaging experiment and report.

## 6. Explicit exclusions

No production installer, no code signing, no update server, no first-run wizard.

## 7. Dependencies

T-004.

## 8. Expected modules and files

`spikes/S7-Installer/*`; `docs/spikes/S-7.md`.

## 9. Implementation guidance

Record exact tool versions and commands. Be explicit about what needs administrator rights and what does not. State whether a per-user install with a machine-wide data folder (B-8) works on the shop laptop.

## 10. Database changes

None.

## 11. Acceptance criteria

- [ ] Install, upgrade and uninstall were run on Windows 10 and the results recorded, with the data folder preserved.
- [ ] Interrupted install and running-app upgrade behaviour documented.
- [ ] The report confirms or changes B-8 and ADR-008.

## 12. Unit-test requirements

None.

## 13. Integration-test requirements

None.

## 14. Other test requirements

Manual protocol above.

## 15. Security considerations

Record the data folder permissions after install.

## 16. Failure-handling requirements

Record how a failed upgrade is recovered.

## 17. Documentation updates

Applied in T-012.

## 18. Completion conditions

Meets `docs/DEFINITION_OF_DONE.md`; the report is committed.
