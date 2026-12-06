# T-008: Spike S-6: scanner burst detection

## 1. Ticket ID and title

T-008: Spike S-6: scanner burst detection

## 2. Business objective

Make sure the shop's own scanner is recognised reliably, never types into the wrong field, and is not confused with the cashier typing.

## 3. Technical context

`HARDWARE_INTEGRATION.md` section 2; `TESTING_STRATEGY.md` section 5 (S-6); FR-HW-01; FR-BAR-02.

## 4. Functional requirements

1. A throwaway WPF test app in `spikes/S6-Scanner/` that captures key presses at window level and shows each character with its timestamp.
2. It classifies a burst as a scan when at least 4 characters arrive no more than 40 ms apart and end with the configured suffix (default Enter); thresholds are editable.
3. **Owner steps:** scan at least 30 different real product barcodes (retail, Code 128 and EAN-13 if available); type quickly by keyboard; type with one finger; record inter-character timings; read the scanner's prefix and suffix settings from its manual or configuration barcodes.
4. Test that scans are ignored while a dialog is open and do not land in an unrelated field.
5. Record the scanner model, interface mode and symbologies read.
6. Write `docs/spikes/S-6.md`. (Scanning a printed label is part of T-009.)

## 5. Scope

The test app, measurements and report.

## 6. Explicit exclusions

No catalogue lookup, no production adapter (T-093).

## 7. Dependencies

T-001.

## 8. Expected modules and files

`spikes/S6-Scanner/*`; `docs/spikes/S-6.md`.

## 9. Implementation guidance

Report the slowest scan burst and the fastest human typing burst; recommend thresholds with margin. Note any scanner that sends a prefix or a different suffix.

## 10. Database changes

None.

## 11. Acceptance criteria

- [ ] The report lists scanner model, mode, prefix and suffix, symbologies read, and measured timings.
- [ ] No false scan from human typing and no missed scan across the test set, or the failure is documented.
- [ ] Dialog and wrong-field protection verified.
- [ ] Recommended default thresholds are stated and compared with B-6 (4 characters within 40 ms).

## 12. Unit-test requirements

None.

## 13. Integration-test requirements

None.

## 14. Other test requirements

Manual protocol above.

## 15. Security considerations

None.

## 16. Failure-handling requirements

If the scanner cannot be configured to send a suffix, report the alternative (timing only).

## 17. Documentation updates

Applied in T-012.

## 18. Completion conditions

Meets `docs/DEFINITION_OF_DONE.md`; the report is committed.
