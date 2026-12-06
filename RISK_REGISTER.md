# Risk register

**Purpose:** known risks, how likely and how bad, and what reduces them. Likelihood and impact: H, M, L. Review at every gate and every release. **Status:** updated 4 Dec 2026.

| ID | Risk | L/I | Mitigation | Status |
|---|---|---|---|---|
| R-01 | Device failure or power loss destroys data; single PC, no UPS | H/H | UPS or laptop battery, SSD, hourly USB replication, visible off-site age, tested restore, plain residual-risk statement | Open |
| R-02 | Backup key or PIN lost; owner locked out | M/H | Recovery sheet with forced confirmation; PIN-reset code; no vendor copy | Open |
| R-03 | Sinhala receipts unreadable, slow or mis-shaped on the real printer | M/H | Spike S-2 on the exact printer; driver-printing fallback; Sinhala headings with English item names | Open |
| R-04 | Accounting errors in returns, credit and discount allocation | M/H | Approved rules and golden vectors; property tests; reconciler after every scenario; no ticket in these areas without approved rules | Open |
| R-05 | Cost distortion from negative stock and wrong receipts | H/M | D-06 rules; void-and-re-enter; estimate labelling | Open |
| R-06 | Go-live data not ready: catalogue, barcodes, balances | H/H | Go-live workstream; opening-balance import; pilot with a subset | Open |
| R-07 | Scope and effort overrun for one developer plus Copilot | H/H | Phasing; small tickets; no R2 work before R1 acceptance | Open |
| R-08 | Google OAuth limits and token expiry | M/M | R1 uses a synced folder; revisit at R2 | Mitigated for R1 |
| R-09 | Update channel compromise; unsigned installer warnings; code-signing access | M/H | Published checksum in R1; signed packages and a purchased certificate in R2 | Open |
| R-10 | Licence copying | M/M | Signed licence file in R2; do not over-invest | Open |
| R-11 | No tax support limits the market; VAT-registered shops need an approved secured POS | M/H | D-18 tax seams in R1; scope R2 module when the IRD publishes the specification | Open |
| R-12 | Wrong system clock | M/M | Clock guard; monotonic sequence | Mitigated by design |
| R-13 | Malware or ransomware on a shared shop PC | M/H | Disconnected USB rotation, versioned off-site copy, no administrator rights, antivirus guidance | Open |
| R-14 | Windows 10 laptop: regular support ended 14 Oct 2025; consumer extended updates run to 12 Oct 2027 but cannot be used in commercial scenarios | M/M | Check CPU generation; upgrade to Windows 11 if eligible, otherwise replace the laptop before Oct 2027; product supports both | Open |
| R-15 | Personal-data compliance (Personal Data Protection Act No. 9 of 2022) | L/M | Collect minimum customer data; verify applicability and phased commencement | Open |
| R-16 | Remote support burden for non-technical owners | H/M | Diagnostics export; remote-support tool; Sinhala manual in R2 | Open |
| R-17 | Hardware variance: scanner suffix settings, clone printers with uneven ESC/POS support | M/M | Hardware test tools; supported-hardware list; spikes S-2 and S-6 | Open |
| R-18 | The IRD secured-POS specification and approval process are unpublished, so R2 cannot be fully scoped | M/H | Monitor IRD notices; ask the IRD directly; keep seams open | Open (OPEN-07) |
| R-19 | Hardware spikes have not run; design items marked [S] may change | H/M | Sprint 0 runs S-1 to S-8 first; each spike lists its fallback | Open |
| R-20 | A Copilot-written defect in financial logic passes review | M/H | Golden vectors, property tests, reconciler, review checklist, small tickets, no merge without evidence | Open |
