# Decisions

**Purpose:** the dated register of decisions and architecture decision records (ADRs). The latest dated entry wins over any other document. To change anything approved, add a new entry; never edit history. Architecture changes need a proposed ADR and the owner's approval first.

## 1. Business decisions

| ID | Decision | Approved |
|---|---|---|
| D-01 | Refunds on credit and mixed invoices are receivable-first: the refund first reduces the invoice's outstanding amount; cash only for the excess | 30 Nov 2026 |
| D-02 | One reversal mechanism; cancellation is a full return, always owner-authorized | 30 Nov 2026 |
| D-03 | Owner-PIN matrix; discount ceiling default 5%, owner-configurable; no cached owner mode | 30 Nov 2026 |
| D-04 | Minimal cash-in and cash-out entries (amount, reason, PIN) | 30 Nov 2026 |
| D-05 | Many cash sessions per day, one open at a time; close blocked while held sales exist; a closed session is never reopened | 30 Nov 2026 |
| D-06 | Costing: blended average on receipt; when on-hand was zero or negative, new average = receipt cost; sale lines snapshot the average; history never restated; gross profit is an estimate | 30 Nov 2026 |
| D-07 | Returned goods restocked at original cost; damaged lines record a loss instead | 30 Nov 2026 |
| D-08 | Random backup key, never derived from the PIN; printed recovery sheet also carrying the PIN-reset code; no vendor copy | 30 Nov 2026 |
| D-09 | R1 off-site backup through a synced folder; native Google OAuth upload in R2 | 30 Nov 2026 |
| D-10 | Backup after each day-close and hourly while open; loss window at most 1 hour with USB attached, 24 hours otherwise; retention 30 daily, 12 weekly, 12 monthly with safeguards | 30 Nov 2026 |
| D-11 | A barcode maps to an item unit, many per item; symbology decided after the scanner test | 30 Nov 2026 |
| D-12 | Money at 2 decimals; optional bill rounding, off by default | 30 Nov 2026 |
| D-13 | Optional Sinhala product names with English fallback; per-shop receipt language in R1; Tamil excluded | 30 Nov 2026 |
| D-14 | R1: manual installer, versioned migrations, licence seam, no hardware binding; automatic updates in R2 | 30 Nov 2026 |
| D-15 | R1 first-shop go-live and R2 commercial release phasing | 30 Nov 2026 |
| D-16 | No tax calculation in R1; price and receipt models leave room for tax | 30 Nov 2026 |
| D-17 | Credit customers need name and phone; duplicate-phone warning; no ID numbers | 30 Nov 2026 |
| D-18 | The VAT-registered market is a conditional R2 target; build tax seams in R1; fix R2 scope when the IRD publishes the secured-POS specification | 2 Dec 2026 |
| D-19 | Delivery workflow: Copilot takes one ticket at a time, delivers it as one Conventional Commit, and opens its pull request against `development`; `development` is the default branch and `main` holds releases only; the owner squash-merges ticket pull requests and promotes `development` to `main` by pull request | 4 Dec 2026 |

## 2. Gate outcomes

| Gate | Outcome |
|---|---|
| 0 (2 Dec 2026) | Requirements baseline v1.0 approved; all small additions beyond the original brief kept |
| 1 (2 Dec 2026) | .NET (C#) with WPF and SQLite approved (SQLite called optional, so persistence stays behind interfaces); Stage 1 decisions 2 to 5 accepted as recommended |
| 2 (4 Dec 2026) | Stage 2A choices (seven) and Stage 2B choices B-1 to B-9 approved; hardware spikes S-1 to S-8 moved into Sprint 0; items marked [S] remain provisional |
| 3 (4 Dec 2026) | Sprint plan and backlog (14 sprints, 99 R1 tickets, 19 detailed tickets) recorded as approved by default because the owner said to continue; recommended options taken: spikes first, just-in-time refinement, one ticket at a time to Copilot, zero required approvals with owner-only merge. The owner's Copilot access (coding agent or IDE agent mode) is still unanswered |
| 4 | Release-readiness criteria in `docs/RELEASE_READINESS.md` drafted 4 Dec 2026; awaiting approval |

## 3. Design choices

- **Part A (domain and database):** quantities in thousandths of a base unit with 0 to 3 decimals per selling unit and costs in 1/10,000 cent; receipt reversal uses the inverse-average formula (approximate if a later receipt intervened); a return that would pay out more cash than was received is rejected; cancellation allowed at any time with owner PIN; legacy balance is one invoice dated at go-live; tax-inclusive totals with reserved tax columns; cash and credit as columns on the sale.
- **B-1** Backups are full plus incremental, created once and replicated. **B-2** Explicit SQL, no ORM change tracking. **B-3** Argon2id PIN hashing with the lockout schedule. **B-4** Authorization additions beyond D-03 (PIN to open the drawer without a sale, create items, units and barcodes, deactivate items, see purchase history and the audit log). **B-5** No listening ports and no outbound calls in R1. **B-6** Scanner detection defaults of 4 characters within 40 ms. **B-7** Checkout shortcuts and quick-cash buttons. **B-8** Per-user program install with a machine-wide data folder. **B-9** The recovery sheet design and the rule that every restore needs it.

## 4. Amendments to the baseline

- **AM-02** Windows 10 22H2 and Windows 11 are supported R1 platforms (the first shop runs Windows 10).
- **AM-05** Tax: R1 unchanged apart from the tax seams in FR-TAX-01; R2 gains a conditional tax and fiscal compliance module (FR-TAX-02). Reasoning: the VAT (Amendment) Act No. 14 of 2026 requires VAT-registered persons to use approved secured POS machines within three months of a date still to be prescribed, with the specification unpublished.
- **AM-07** R1 installer integrity is a published SHA-256; Authenticode signing is R2.

## 5. ADRs

Each ADR has: context, options, decision, rejected alternatives, consequences. Status is Accepted unless marked.

- **ADR-001 Application platform.** Options: .NET 10 with WPF; Electron with TypeScript; Tauri 2; a local web app. **Decision:** .NET 10 LTS with WPF. **Why:** arithmetic safety (built-in decimal), support horizon (.NET 10 supported to 14 Nov 2028; Electron supports only the latest three majors on an 8-week cadence, so about six months per major), Windows integration, no native-module rebuilds, small footprint. **Cost:** the owner must review and maintain C#. **Fallback:** Electron with its upgrade, native-module and decimal-discipline costs.
- **ADR-002 Database.** Options: SQLite; PostgreSQL service; SQL Server Express; embedded NoSQL. **Decision:** SQLite, WAL, synchronous=FULL, scaled integers, constraints and triggers. **Why:** embedded, transactional, no service to maintain; FULL syncs the WAL after each commit so committed transactions survive power loss, and transactions survive an application crash regardless. **Cost:** no native decimal, one writer, hardware must honour flush (spike S-4). Persistence stays behind repository interfaces.
- **ADR-003 Local data protection.** **Decision:** no application-level encryption of the live database in R1; Windows disk encryption recommended; backups always encrypted. **Why:** the key would live on the same machine, a Windows reinstall could make a bound key unreadable, and it adds a native dependency. **Revisit when:** the IRD publishes the secured-POS specification, a customer requires it, or theft becomes a real risk.
- **ADR-004 Backup engine.** **Decision:** verified online snapshot; envelope encryption to a public key whose private half exists only on the recovery sheet (ECDH P-256, HKDF-SHA256, AES-256-GCM in frames); full plus incremental by sequence; created once, replicated to destinations. **Rejected:** symmetric key wrapped by the Windows account; PIN-derived key; vendor-held key; hourly full copies; page-level replication.
- **ADR-005 Receipt printing.** **Decision:** raw ESC/POS through the Windows spooler with Sinhala rendered as raster; driver printing as a switchable fallback. **Rejected:** direct USB bypassing the spooler (needs driver replacement per printer).
- **ADR-006 Scanner.** **Decision:** keyboard-wedge burst detection by timing and terminator. **ADR-007 Fonts and PDFs:** bundled Sinhala font; shaping-capable PDF library chosen by spike S-8; symbology decided after scanner and label tests.
- **ADR-008 Installer, updates, signing.** **Decision:** self-contained build; Velopack; unsigned R1 installed in person with a published checksum; a commercial code-signing certificate before remote distribution, because Microsoft's low-cost Artifact Signing is limited to organizations in the USA, Canada, the EU and the UK and individuals in the USA and Canada.
- **ADR-009 Off-site backup.** **Decision:** R1 uses a synced folder labelled "copied to synced folder"; native Google upload in R2. **Why:** an OAuth consent screen left in Testing issues refresh tokens that expire after 7 days, and new OAuth clients start unverified with a 100-user cap.
- **ADR-010 Internal architecture.** **Decision:** layers (Domain, Application, Infrastructure, UI); one use case per transaction; client-generated idempotency keys; a reconciler used in tests, weekly and before backups; a tax seam (tax code and rate, TIN fields, immutable invoice snapshots, an outbox nothing reads in R1); no services, queues or distributed components.

## 6. How to add an entry

Copy the format above, give it the next ID and today's date, state the decision and the reason, list what documents change, and get the owner's approval before it takes effect.
