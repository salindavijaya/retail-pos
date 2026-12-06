# Deployment guide

**Purpose:** how the product is installed, set up, operated, updated and recovered at a shop, plus what the shop must provide. **Status:** approved at Gate 2 (4 Dec 2026); updated as spikes S-1, S-5 and S-7 report.

## 1. What the shop needs

- A 64-bit Windows 10 22H2 or Windows 11 computer with at least 4 GB RAM (8 GB at the first shop), a solid-state drive strongly recommended, a 1366x768 or larger display. The first shop's machine is an i5 laptop with 8 GB RAM running Windows 10.
- An 80mm USB thermal receipt printer that accepts ESC/POS raster images and the cut command through the Windows spooler, with its manufacturer's Windows driver installed.
- A USB HID barcode scanner that types like a keyboard and ends with Enter (or another configurable suffix).
- At least one USB drive reserved for backups, kept normally disconnected on a rotation if possible.
- Power protection: a UPS if at all possible. A laptop battery keeps the computer running through short power cuts, but the printer and any external monitor still lose power. Without a UPS, tell the owner plainly that a power cut during a sale can lose the sale in progress and that a hard power-off carries a small risk of storage damage.

## 2. Windows 10 and Windows 11

Windows 10 left regular support on 14 October 2025. Microsoft's consumer extended-updates programme now runs to 12 October 2027 but cannot be used in commercial scenarios, so a shop laptop may not qualify. Windows 11 officially supports Intel Core 8th generation and newer. Before go-live check the laptop's CPU generation and run the Microsoft PC Health Check; upgrade to Windows 11 if eligible, otherwise plan to replace the laptop before October 2027. The product supports both systems in R1.

## 3. Computer preparation

- Turn off sleep and hibernation while plugged in; set the screen timeout sensibly.
- Create one Windows account for the shop; do not use it as an administrator for daily work.
- Turn on Windows disk encryption (BitLocker or device encryption) if the edition and hardware allow it. The product does not encrypt its live database in R1.
- Keep antivirus on. Advise the owner not to use the counter PC for browsing, downloads or unknown USB sticks.
- Set the clock and time zone (Asia/Colombo) and check the CMOS battery if the date ever resets.

## 4. Installation

1. Verify the installer's published SHA-256.
2. Run the installer. It installs the program per user and creates the data folder under `%ProgramData%`. It never touches the data folder on uninstall unless the owner explicitly chooses "remove all data".
3. Start the app. The first-run wizard asks for: languages; shop details; operator credential and owner PIN; the recovery sheet (generate, print or save, and prove it is readable); printer selection and test print including the Sinhala sample; scanner test; backup destinations (warn if only the local store is chosen); initial data.
4. Store the recovery sheet away from the computer. Tell the owner: without it, backups cannot be read, and the app cannot recover a lost sheet.

## 5. Go-live data (a workstream, not a feature)

1. Collect the catalogue: names, SKU, units and factors, selling prices, purchase costs, barcodes, opening stock quantities. Start with a subset if needed.
2. Collect customers and their current credit balances from the shop's paper book.
3. Import with the published templates (preview, fix errors, commit). The app takes a backup before every commit.
4. Spot-check stock and balances against the shelf and the book.
5. Take the first backup and restore it as a test.
6. Open the first cash session with the real opening cash.

## 6. Daily routine for the owner

Open the day (check the opening cash); trade; close the day (resolve held carts, count cash, read shortage or excess); watch the backup status; plug in the backup USB drive at least daily so replication runs; look at the status banner for warnings.

## 7. Updates (R1)

1. Owner PIN, "prepare for update": the app takes and verifies a full backup.
2. Close the app and run the vendor's installer after checking its SHA-256.
3. On the next start the app keeps a pre-migration copy, runs migrations, then the integrity check and reconciler.
4. If a migration fails, the app restores the copy automatically and refuses to run on a half-migrated database. Reinstall the previous installer and restore the pre-update backup if needed. Send the diagnostic bundle to the vendor.

## 8. Recovery

- **Restart after a crash or power cut:** open the app; it recovers the database and offers any autosaved cart. If it reports a problem, use the recovery screen to restore the latest verified backup.
- **Computer replacement:** install the app on the new computer, choose "restore from backup" in the wizard, select the USB or synced folder, enter the recovery key from the sheet.

## 9. Residual risks to state to every owner

A local backup on the same disk does not protect against disk failure. A USB drive left plugged in is lost with the computer in fire, theft or flood. Off-site safety needs a recent copy somewhere else. A lost recovery sheet means unreadable backups. A power cut without a UPS can lose the bill in progress.

## 10. Support

The owner can export a diagnostic bundle (customer names and phones masked, no PIN or key material). Remote support method and the Sinhala user manual are R2 deliverables.
