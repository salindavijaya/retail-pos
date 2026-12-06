# T-004: Spike S-1: WPF, Sinhala UI and laptop facts

## 1. Ticket ID and title

T-004: Spike S-1: WPF, Sinhala UI and laptop facts

## 2. Business objective

Find out, before any screen is built, whether a .NET WPF app shows and accepts Sinhala correctly on the shop's Windows 10 laptop, and record the laptop facts the design still lacks.

## 3. Technical context

`TESTING_STRATEGY.md` section 5 (S-1); `HARDWARE_INTEGRATION.md` section 3; `REQUIREMENTS.md` OPEN-01; ADR-001 fallback.

## 4. Functional requirements

1. A throwaway WPF app in `spikes/S1-WpfSinhala/` that shows the Sinhala sample from `HARDWARE_INTEGRATION.md` section 7 at about 9, 11 and 13 pt in the bundled candidate font and in Nirmala UI, a text box for Sinhala typing, and a grid of 48 px buttons for touch testing.
2. It displays and logs: startup time, working-set memory, the display resolution and scaling.
3. **Owner steps on the shop laptop:** run the app; type Sinhala with the Windows Sinhala keyboard and with the Windows touch keyboard; tap the 48 px buttons by touch; record cold start time three times after a restart; record memory in Task Manager.
4. **Laptop facts to record:** CPU model and generation, RAM, storage type (SSD or HDD), touchscreen yes or no, battery capacity or condition, Windows edition and build, whether BitLocker or device encryption is available, the Windows 11 PC Health Check result.
5. Write `docs/spikes/S-1.md` with results, photos or screenshots, and a pass or fail against the S-1 criteria.

## 5. Scope

The spike app, the measurements and the report.

## 6. Explicit exclusions

No production code, no business logic, no database, no printing. The spike folder is not part of the release solution and is not built by CI.

## 7. Dependencies

T-001.

## 8. Expected modules and files

`spikes/S1-WpfSinhala/*`; `docs/spikes/S-1.md`.

## 9. Implementation guidance

Keep the app tiny. Record exact versions. If conjuncts such as ශ්‍රී render wrongly, test the second font and note which works. Recommend the Sinhala font and the fallback if the criteria fail.

## 10. Database changes

None.

## 11. Acceptance criteria

- [ ] The report states pass or fail for: Sinhala conjuncts render correctly, Sinhala keyboard and touch-keyboard input work, 48 px touch targets work, startup time and memory are recorded.
- [ ] All laptop facts in requirement 4 are recorded.
- [ ] The report recommends the font, confirms or challenges ADR-001 and names any change to `ARCHITECTURE.md`.

## 12. Unit-test requirements

None.

## 13. Integration-test requirements

None.

## 14. Other test requirements

Manual protocol above, with evidence.

## 15. Security considerations

No personal or shop data in photos or logs.

## 16. Failure-handling requirements

If the criteria fail, the report names the fallback from `TESTING_STRATEGY.md` section 5 and what it would cost.

## 17. Documentation updates

Applied in T-012.

## 18. Completion conditions

Meets `docs/DEFINITION_OF_DONE.md`; the report is committed.
