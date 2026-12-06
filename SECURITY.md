# Security and authorization

**Purpose:** who may do what, how credentials are protected, what is audited and how local data is protected. **Status:** approved at Gate 2 (4 Dec 2026). Threat model decisions: ADR-003.

## 1. Principals

- **Operator:** the shared login, a PIN or password of at least 4 characters set at setup. An idle lock is configurable and off by default. An optional counter-user selector, with no password, is recorded on every event.
- **Owner:** a separate PIN of at least 6 digits, entered at the moment of each protected action. There is no cached "owner mode".
- The app runs as a standard Windows user, never as administrator.

## 2. PIN storage and lockout

- **Hashing:** Argon2id with at least the OWASP minimum (19 MiB memory, 2 iterations, 1 lane). If no suitable Argon2id library is chosen, PBKDF2-HMAC-SHA256 at 600,000 or more iterations is the OWASP alternative. Parameters and salt are stored with each hash so the cost can be raised later.
- **Honest limit:** hashing cannot protect a short PIN if someone copies the database file. The PIN is a screen-level control, not a cryptographic secret. Never derive any encryption key from it.
- **Lockout:** after 5 consecutive wrong entries the owner PIN locks for 1 minute; each further failure doubles the lock up to 30 minutes. The failure count and unlock time persist across restarts and every failure is audited. A changed system clock could shorten a lock; the clock guard records that.
- **Recovery code:** printed on the recovery sheet; resets the PIN; shares the same failure counter; works once, after which a new code must be printed.

## 3. Authorization matrix

Enforced by `IAuthorizationService.Require(action)` at the start of each use case. Each row needs a test: operator refused, owner accepted.

| Action | Rule |
|---|---|
| Complete a cash, credit or mixed sale | Operator |
| Discount up to the ceiling (default 5%) | Operator |
| Discount above the ceiling | Owner PIN |
| One-off price override | Owner PIN |
| Quick-register a customer; hold, recall or cancel an unfinished cart | Operator |
| Reprint a receipt | Operator; counted and audited |
| Return, cancellation or refund | Owner PIN |
| Open the cash drawer without a sale | Owner PIN |
| Record a repayment; view statements and outstanding lists | Operator |
| Write-off or adjustment | Owner PIN |
| Open or close a cash session | Operator |
| Cash-in or cash-out | Owner PIN |
| Confirm the date after a clock-guard block | Owner PIN |
| Record or reverse a stock receipt | Owner PIN |
| Manual stock correction | Owner PIN |
| Change a selling price or purchase cost | Owner PIN |
| Create an item, unit or barcode; deactivate an item | Owner PIN |
| Edit names, category, brand or notes | Operator |
| Print barcode labels | Operator |
| Sales, discount, cancellation and cash reports | Operator |
| Profit, cost, inventory valuation and purchase history | Owner PIN |
| Exports | The rule of the report exported |
| Import | Owner PIN |
| View the audit log | Owner PIN |
| Run a backup | Operator |
| Restore; change backup destinations or retention | Owner PIN |
| Change settings, receipt branding, discount ceiling, hardware | Owner PIN |
| Install an update | Owner PIN |
| Change the owner PIN | Current owner PIN |
| Reset the owner PIN | Recovery code |

## 4. Audit event types

Every row records time, sequence, operator, counter user, whether owner-authorized, and before and after values where they exist. Audit rows are written in the same transaction as the action (INV-12), are never edited and are never deleted.

- **Sales:** SALE_COMPLETED, PRICE_OVERRIDE, DISCOUNT_ABOVE_CEILING, NEGATIVE_STOCK_ACK, CART_CANCELLED_NONEMPTY, REPRINT.
- **Returns and credit:** RETURN_POSTED, CANCELLATION_POSTED, REPAYMENT_POSTED, WRITE_OFF, ADJUSTMENT.
- **Stock and catalogue:** RECEIPT_POSTED, RECEIPT_REVERSED, STOCK_ADJUSTED, PRICE_CHANGED, COST_CHANGED, ITEM_CREATED, ITEM_DEACTIVATED, BARCODE_CHANGED, IMPORT_COMMITTED.
- **Cash:** SESSION_OPENED, SESSION_CLOSED, CASH_IN, CASH_OUT, DRAWER_OPENED, CLOCK_GUARD.
- **System:** BACKUP_RUN, BACKUP_FAILED, RESTORE, SETTINGS_CHANGED, MIGRATION, UPDATE_INSTALLED, KEY_PAIR_REPLACED.
- **Authentication:** PIN_OK, PIN_FAILED, PIN_CHANGED, RECOVERY_CODE_USED.

## 5. Local data protection rules

- Business data lives in a machine-wide data folder writable only by the shop's Windows users; the program folder is read-only to standard users.
- R1 opens no listening port and makes no outbound call. In R2 the only outbound calls are the update host and Google.
- Logs never contain PINs, keys, recovery codes or full phone numbers (masked to the last 3 digits). Amounts and item names are allowed.
- Diagnostic bundles mask customer names and phones and omit credential tables and key material.
- No live-database encryption in R1. The deployment guide recommends Windows disk encryption and gives antivirus and ransomware guidance, including a rotated, normally disconnected USB drive.
- The database rejects UPDATE and DELETE on posted records. Tampering with files on disk by someone with file access is detectable only after the fact; tamper-evident hash chains are a later option and may become required by the IRD secured-POS specification.

## 6. Threats considered

1. A dishonest or curious operator using the UI: the matrix, the audit log and the absence of delete paths.
2. Someone with Windows access editing the database file: not preventable on a local file; triggers stop casual edits.
3. A stolen or lost laptop: Windows disk encryption plus always-encrypted backups.
4. Ransomware or malware on a shared shop PC: off-site and disconnected copies, no administrator rights.
5. Accidental deletion or corruption: no delete screens, safety copy before restore, integrity checks.

## 7. Clock guard

Sales are blocked when the system time is more than 5 minutes behind the last recorded timestamp, until the owner confirms the date with the PIN. A jump forward of more than 7 days raises a warning only. Sequence numbers keep ordering correct whatever the clock says.

## 8. Required security tests

One test per matrix row; lockout survives a restart; triggers reject UPDATE and DELETE; an automated scan finds no secrets in logs or diagnostic output; a tampered or truncated backup fails to restore; an older-schema backup restores and a newer one is refused.
