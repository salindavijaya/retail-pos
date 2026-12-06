# T-026: Cash expected-closing calculator and session rules

## 1. Ticket ID and title

T-026: Cash expected-closing calculator and session rules

## 2. Business objective

Tell the owner exactly how much cash the till should hold at close and flag any shortage or excess, without counting credit sales as cash.

## 3. Technical context

`DOMAIN_RULES.md` section 9 (SPEC-H) and vector H-1; D-04, D-05; INV-08, INV-09; FR-CSH-03, FR-CSH-06.

## 4. Functional requirements

1. A pure function computes expected closing cash as opening plus the sum of the session's cash entries, where cash entries carry a sign by type: SALE_CASH, REPAYMENT and CASH_IN positive; REFUND and CASH_OUT negative.
2. A pure function computes the cash retained from a sale as tendered minus change, and rejects change that is negative or above tendered.
3. Variance is counted minus expected, positive for excess and negative for shortage.
4. A small state machine allows only OPEN to CLOSED once and rejects any entry for a closed session.
5. A function decides whether closing is allowed given the number of held drafts (blocked when any exist).
6. A function proposes the opening cash from the previous counted close and flags a difference from the entered figure.

## 5. Scope

The pure functions, the state machine and tests.

## 6. Explicit exclusions

No persistence, no authorization, no UI, no printing.

## 7. Dependencies

T-020.

## 8. Expected modules and files

`src/Pos.Domain/Cash/*`; `tests/Pos.Domain.Tests/Cash/*`.

## 9. Implementation guidance

Keep entry types as a closed set so adding one later is a deliberate change.

## 10. Database changes

None.

## 11. Acceptance criteria

- [ ] H-1: opening 10,000; cash sale 2,000 (tendered 2,500, change 500); mixed sale 1,000 cash; repayment 1,500; refund 800; cash-out 4,000; cash-in 500; expected 10,200; counted 10,150 gives variance -50.
- [ ] Credit portions never produce a cash entry in any helper.
- [ ] A closed session rejects entries and cannot reopen.
- [ ] Closing is blocked while held drafts exist.

## 12. Unit-test requirements

Vector H-1; sign rules per entry type; invalid change; state machine transitions; opening carry-over difference flag.

## 13. Integration-test requirements

None.

## 14. Other test requirements

Property tests: expected equals opening plus the signed sum for random entry lists.

## 15. Security considerations

None.

## 16. Failure-handling requirements

Typed failures only.

## 17. Documentation updates

Traceability row for 2.10.

## 18. Completion conditions

Meets `docs/DEFINITION_OF_DONE.md`.
