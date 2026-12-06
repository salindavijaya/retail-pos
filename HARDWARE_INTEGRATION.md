# Hardware integration

**Purpose:** how the application talks to the receipt printer, barcode scanner, touchscreen, cash drawer and USB drives, and how the hardware is tested. **Status:** approved at Gate 2 (4 Dec 2026). Items marked [S] are confirmed by spikes on the shop's hardware; the shop's printer and scanner models are not yet known.

## 1. Receipt printer

- **Selection:** the owner picks an installed Windows printer in settings. The app sends raw ESC/POS bytes to it through the spooler [S-2].
- **Commands used:** initialize, alignment, raster image (GS v 0), cut, drawer pulse. A text mode for English-only receipts is a setting.
- **Renderer:** lays the receipt out, draws shaped text into a monochrome bitmap at the configured dot width (default 576; options 384 and 512), and sends it in bands of a few hundred rows so cheap printers' buffers are not overrun (band height set by S-2). Three text sizes; the smallest legible size is found by S-2.
- **Print queue:** non-financial table `print_jobs` (QUEUED, PRINTING, DONE, FAILED) written after the sale commits. A failed job is retried twice, then raises a "print failed, reprint" notice. After a crash, jobs left in PRINTING are shown as "may not have printed" and need the operator's decision, so a receipt is never printed twice silently.
- **Limits:** the spooler cannot read the printer's own status, so paper-out may not be detectable; the operator checks visibly and reprint is always available.
- **Reprints** carry a COPY marker, a reprint count and an audit row.
- **Fallback:** driver-printing mode renders the same layout as a Windows document through the printer driver. If neither mode gives legible Sinhala, the receipt falls back to Sinhala headings and footers with English item names (R-03).
- **Raw-mode rule:** printing is never part of the sale transaction.

## 2. Barcode scanner (keyboard wedge)

- On the checkout screen the app listens at window level and classifies a burst as a scan when at least 4 characters arrive with no more than 40 ms between them and end with the configured suffix (default Enter) [S-6]. Anything slower is typing.
- Prefix and suffix are configurable. The scanner test screen shows each character with its timing and suggests thresholds after five test scans.
- A scan matches `barcodes.code` exactly and case-sensitively. One match adds the item; several open a chooser; none starts quick-add. Scanning the same item again adds one unit to the existing line (a setting can create separate lines).
- A "quantity x scan" shortcut: type a quantity, press x, then scan.
- While a dialog is open, scans are ignored with a short beep so they never land in the wrong field.

## 3. Touchscreen

Targets in checkout are at least 48 px. Nothing needs hover, double-tap or press-and-hold. Lists scroll by drag and also have large scroll buttons. Quantity, payment and PIN dialogs use an app-provided numeric keypad so they do not depend on the Windows touch keyboard. Text entry uses the physical keyboard or the Windows touch keyboard, which S-1 checks with Sinhala input.

## 4. Cash drawer

Off by default. When enabled, a drawer pulse is sent through the printer on a cash sale. Opening the drawer without a sale needs the owner PIN and writes DRAWER_OPENED.

## 5. USB drives

A watcher listens for Windows device-arrival events and identifies a volume by its volume identity, not its drive letter. A configured drive triggers backup replication at once. Removal mid-copy is safe because files are written under a temporary name and renamed on completion.

## 6. Test tools and supported hardware

One screen runs the printer test (text, Sinhala sample, barcode, cut, drawer), the scanner test, a touch-target test and a drawer test, and logs results to diagnostics. The supported-hardware list requires, at minimum, a printer that accepts raster images and the cut command through the spooler, and a scanner that acts as a keyboard with a configurable suffix.

## 7. Sinhala print test (spike S-2, manual part)

Do this on the shop printer with the manufacturer's Windows driver, not "Generic / Text Only".

```
ශ්‍රී ලංකා
සහල් (කිලෝ 1)      රු. 250.00
සීනි (කිලෝ 1)       රු. 280.00
සිමෙන්ති බෑග් 1    රු. 2,150.00
මුළු එකතුව          රු. 2,680.00
ස්තූතියි! නැවත එන්න
```

1. Paste the sample into Word or Chrome in Nirmala UI at about 9, 11 and 13 pt.
2. Print each size at 80 mm paper width with no margins.
3. Check that conjuncts such as ශ්‍රී are intact, nothing is clipped and the text is readable.
4. Record the printer model, driver name, dot width and the smallest legible size, with photos.

## 8. Hardware spikes

S-1 platform and Sinhala UI; S-2 printing; S-4 durability (repeated hard power-offs on the laptop); S-5 backup and restore; S-6 scanner; S-7 installer; S-8 label PDF. Pass criteria are in `TESTING_STRATEGY.md`.
