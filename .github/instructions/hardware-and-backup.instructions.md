---
name: 'Hardware, backup and security-critical code'
description: 'Printing, scanner, USB, backup, restore and credentials'
applyTo: 'src/Pos.Infrastructure.Printing/**,src/Pos.Infrastructure.Hardware/**,src/Pos.Infrastructure.Backup/**'
---
# Hardware, backup and recovery code

- Read `HARDWARE_INTEGRATION.md` and `BACKUP_AND_RECOVERY.md` first. Printing is never inside the sale transaction; a printer failure never blocks or rolls back a sale.
- Raw ESC/POS goes through the Windows spooler. Sinhala is rendered to a bitmap with proper shaping. Keep band height, dot width and text sizes configurable; the spike results set the defaults.
- Scanner detection is by timing and terminator; ignore scans while a dialog is open.
- Never copy a live database file by hand; use the online backup facility. Write backup files under a temporary name, flush, rename, then verify size and checksum. Never prune a verified backup unless the safeguards in the document allow it.
- Treat every file and device input as untrusted. Never log keys, recovery material or personal data.
- Do not invent crypto. Use the .NET base library constructions named in the document.
- Hardware behaviour must be proven on the shop's hardware; say clearly in the pull request what was and was not tested on real devices.
