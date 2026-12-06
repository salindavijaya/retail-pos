# T-009: Spike S-8: label PDF with Sinhala and barcodes

## 1. Ticket ID and title

T-009: Spike S-8: label PDF with Sinhala and barcodes

## 2. Business objective

Pick a PDF approach and a barcode symbology that produce labels a print shop can print and the shop's scanner can read, with Sinhala names shown correctly.

## 3. Technical context

`DECISIONS.md` ADR-007; FR-BAR-03, FR-BAR-04, FR-BAR-06; D-11; `TESTING_STRATEGY.md` section 5 (S-8).

## 4. Functional requirements

1. A throwaway generator in `spikes/S8-LabelPdf/` that produces a PDF sheet of labels (a simple grid) with: item name in English and Sinhala (including conjuncts), a Code 128 barcode, an EAN-13 in-store-range barcode, a human-readable code and an optional price.
2. Try at least two candidate PDF approaches (for example a Skia-based PDF with a shaping engine, and printing a WPF visual to PDF) and compare Sinhala shaping, file size and licence.
3. **Owner steps:** print the sheet on A4 (home or print shop), then scan every barcode with the shop scanner and record results; try small label sizes.
4. Write `docs/spikes/S-8.md` with a comparison, photos and a recommendation of library and symbology.

## 5. Scope

The generator, the comparison and the report.

## 6. Explicit exclusions

No catalogue integration, no layout configuration, no production code (T-126).

## 7. Dependencies

T-001.

## 8. Expected modules and files

`spikes/S8-LabelPdf/*`; `docs/spikes/S-8.md`.

## 9. Implementation guidance

Check licences for commercial use before recommending a library. Record the smallest printed barcode size that scans reliably. Confirm that shop-generated codes avoid clashing with manufacturer EAN prefixes.

## 10. Database changes

None.

## 11. Acceptance criteria

- [ ] Sinhala names shape correctly in the chosen approach, shown by a photo of the printed sheet.
- [ ] Every printed barcode scans with the shop scanner, or each failure is documented.
- [ ] The report recommends a library (with licence) and a symbology for shop-generated barcodes, and names a fallback.

## 12. Unit-test requirements

None.

## 13. Integration-test requirements

None.

## 14. Other test requirements

Manual protocol above.

## 15. Security considerations

None.

## 16. Failure-handling requirements

If no library shapes Sinhala correctly, recommend rendering names to images in the PDF and state the cost.

## 17. Documentation updates

Applied in T-012.

## 18. Completion conditions

Meets `docs/DEFINITION_OF_DONE.md`; the report is committed.
