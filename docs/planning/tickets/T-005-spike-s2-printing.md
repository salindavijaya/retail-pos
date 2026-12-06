# T-005: Spike S-2: raw ESC/POS and Sinhala raster printing

## 1. Ticket ID and title

T-005: Spike S-2: raw ESC/POS and Sinhala raster printing

## 2. Business objective

Prove, on the shop's own receipt printer, that a Sinhala receipt can be printed legibly and quickly, and choose the printing path.

## 3. Technical context

`HARDWARE_INTEGRATION.md` section 1 and section 7; ADR-005; R-03 and R-17 in `RISK_REGISTER.md`; `TESTING_STRATEGY.md` section 5 (S-2).

## 4. Functional requirements

1. A throwaway tool in `spikes/S2-Printing/` that sends raw ESC/POS bytes to an installed Windows printer through the spooler.
2. It prints: English text; the Sinhala sample as a monochrome raster image at about three text sizes; a barcode; and a cut. If a cash drawer is fitted, a drawer pulse.
3. The dot width is configurable (384, 512 and 576) and the raster is sent in configurable band heights.
4. A second path prints the same receipt as a Windows document through the printer driver (P1) for comparison.
5. Measure the time to print a 40-line receipt on each path.
6. Test failure cases and record what the spooler reports: printer switched off, paper out, cable removed mid-print.
7. **Owner steps:** install the manufacturer driver, run the tool, photograph the receipts, and record printer model and driver name.
8. Write `docs/spikes/S-2.md` with results, photos and a recommendation.

## 5. Scope

The spike tool, measurements and report.

## 6. Explicit exclusions

No production code, no receipt layout design beyond the test receipt, no print queue, no database.

## 7. Dependencies

T-001.

## 8. Expected modules and files

`spikes/S2-Printing/*`; `docs/spikes/S-2.md`.

## 9. Implementation guidance

Render text with proper complex-script shaping into a bitmap, convert to 1-bit with a threshold or dithering, and compare both for legibility. Try the smallest sizes that stay readable. Note the printer's actual printable dot width.

## 10. Database changes

None.

## 11. Acceptance criteria

- [ ] The report records printer model, driver, dot width, smallest legible Sinhala size, and 40-line print time on both paths.
- [ ] Conjuncts such as ශ්‍රී are intact and nothing is clipped in the best configuration.
- [ ] The report states pass or fail for S-2 and recommends the primary path (raw raster or driver) with evidence, or recommends the R-03 fallback receipt.
- [ ] Spooler behaviour for the failure cases is documented.

## 12. Unit-test requirements

None.

## 13. Integration-test requirements

None.

## 14. Other test requirements

Manual protocol above, with photos.

## 15. Security considerations

No shop data on test receipts.

## 16. Failure-handling requirements

If neither path gives legible Sinhala, say so plainly and recommend the R-03 fallback.

## 17. Documentation updates

Applied in T-012.

## 18. Completion conditions

Meets `docs/DEFINITION_OF_DONE.md`; the report is committed.
