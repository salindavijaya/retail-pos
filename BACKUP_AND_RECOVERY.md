# Backup and recovery

**Purpose:** how backups are made, protected, replicated, pruned and restored, and what loss each failure causes. **Status:** approved at Gate 2 (4 Dec 2026), including the full-plus-incremental design (B-1). Spike S-5 validates it on real hardware [S].

## 1. Design

**Why not hourly full copies.** Each bill costs roughly 3 KB with indexes, about 0.5 GB a year at 500 bills a day. Copying hundreds of megabytes every hour on a laptop that may have a hard disk, while selling, is not realistic.

- **Full backup:** a snapshot taken with SQLite's online backup API, which copies a consistent image as of the moment it starts while other connections keep working. Never copy a live database file by hand. The snapshot is verified, compressed and encrypted.
- **Incremental backup:** posted tables are append-only with a monotonic sequence, so an incremental holds the rows above the last backed-up sequence from each append-only table, read in one consistent read transaction, plus a complete copy of the small mutable tables (catalogue, customers, suppliers, settings, counters, credentials, sessions).
- **Chain:** each incremental records its sequence range and the full it extends; a gap is detected.
- **Restore** = the latest full plus its incrementals in order; the stock cache is rebuilt by replay and the reconciler runs. If the chain is broken, restore stops at the last good point and states the loss window.
- **Create once, replicate many:** every backup is first written to a local store; replicators copy files to the other destinations.

## 2. File format and keys

- A `.posbak` file has a header (magic, format version, kind, app and schema version, creation time, sequence range, key fingerprint, wrapped data key) followed by a payload encrypted in frames of about 1 MiB with AES-256-GCM. Nonces are bound to the frame number and the last frame is marked, so truncation or reordering is detected. A sidecar JSON manifest lists kind, times, sequence range, size and SHA-256 and contains no business data.
- **Keys:** setup generates a long-term key pair. The PC keeps only the public key. Each backup derives a fresh data key by ECDH (NIST P-256) with that public key through HKDF-SHA256, all available in the .NET base library. The private key exists only on the recovery sheet.
- **Recovery sheet:** shop name, date, key fingerprint, the private key as a QR code and as checksummed character groups for retyping, the PIN-reset code, and instructions in English and Sinhala. Setup forces printing (or saving a PDF) and then a confirmation step in which the owner re-enters a few groups.
- **Consequence:** the PC cannot decrypt its own backups, so every restore needs the sheet.
- **Lost sheet:** the owner can generate a new key pair (owner PIN) that protects future backups; older backups stay under the old key and the app says so.

## 3. Destinations and replication

- Destinations: the local store (always), USB drives and a synced folder. Each destination has a manifest of the files it holds. The replicator copies missing files oldest first, writes each as `.part`, flushes, renames, and verifies size and SHA-256.
- USB arrival starts replication at once; drives are identified by volume identity, not drive letter. An unknown drive prompts once ("use this drive for backups?", owner PIN).
- A synced-folder destination is labelled "copied to synced folder", never "uploaded", because the app cannot see the sync client's progress.
- A local store on the system disk shows the standing notice that it does not protect against disk failure.
- R2 adds native Google Drive upload as another destination.

## 4. Schedule and verification

- **Full:** after each day-close, and otherwise at least every 24 hours at the first idle moment. **Incremental:** hourly while the app runs and new rows exist. A manual button is available. A full backup is forced before an import, a migration, an update and a restore.
- **Verification:** a full is decrypted and decompressed to a temporary file, then passes the integrity check and the reconciler. An incremental is checked by checksum, decryption, sequence continuity and row counts. A failure raises a persistent alert and the file is quarantined, not counted as a backup.
- Backups run at low priority and wait while a sale is being completed.

## 5. Retention

- **Fulls:** daily for 30 days, weekly (Sunday's) for 12 weeks, monthly (the 1st) for 12 months. **Incrementals:** kept 48 hours past the next verified full, then pruned.
- **Safeguards:** the newest three verified fulls and their incrementals are never pruned; nothing is pruned while the newest backup has failed verification; pruning removes only files the app wrote, recognized by header and manifest.
- **Size guard:** the app projects retention size from recent backup sizes and warns when it passes 80% of a destination's free space. Retention counts are adjustable with the owner PIN.

## 6. Status and alerts

Thresholds are configurable. No verified off-device backup for 24 hours is a warning and for 72 hours is urgent; no off-site-capable copy for 7 days is a warning. A missing destination, a failed verification, a broken chain and low disk space each raise an alert. Alerts stay in the header until resolved and use icon, colour and text together.

## 7. Restore

1. Owner PIN, or the first-run wizard's "restore from backup" on a new PC.
2. Choose a source and a restore point from a list showing date, kind and size.
3. Enter the recovery key by scan or retyping.
4. If current data exists, save a safety copy of it.
5. Decrypt, verify, and apply the full and its incrementals into a new database file.
6. Migrate if the backup is older; refuse if it is newer.
7. Run the integrity check and the reconciler, then show a summary (last transaction restored, number of sales, total customer balances) for the owner to check.
8. Swap the files and restart.
9. Review any open cash session and run the clock guard.

If verification fails at any step, current data is untouched.

## 8. Loss windows

| Scenario | What survives | Expected loss | Recovery target |
|---|---|---|---|
| Application crash or power cut, storage healthy | Every committed transaction [S-4] | The uncommitted bill; an autosaved cart is offered back | Ready within the NFR-REC-01 target |
| Disk or laptop failure | The last replicated backup | At most 1 hour with a USB drive attached, 24 hours otherwise | Local restore within 15 minutes, Drive within 30 [S-5] |
| Theft, fire or flood with no off-site copy | The last off-site copy | Everything since it | Depends on the copy |
| Ransomware | A disconnected USB drive or version history in the synced service | Since the last clean copy | As above |
| Recovery sheet lost and PC lost | Nothing readable from encrypted backups | All | None |

Never promise zero data loss. A UPS (or a laptop battery for the computer, noting the printer still loses power) and an SSD are the cheapest large risk reductions and belong in the deployment guide.

## 9. Updates and rollback

A verified full backup precedes every update. The new version keeps a pre-migration copy of the database, runs forward-only migrations and the reconciler, and on failure restores the copy and refuses to run on a half-migrated database. Manual rollback is the previous installer plus the pre-update full backup. An app opens its own schema version or older; it refuses a newer one. R1 migrations only add.

## 10. Required tests

Randomized-history tests: build a history, back up (full and incremental), restore, and require identical reconciler results. Kill the process mid-backup and mid-prune. Corrupt, truncate and reorder backup files. Restore every old backup format. Restore on a second PC from the recovery sheet only. Time local and synced-folder restores on the A-06 dataset.
