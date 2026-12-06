# T-012: Apply spike outcomes to the design documents

## 1. Ticket ID and title

T-012: Apply spike outcomes to the design documents

## 2. Business objective

Close Gate 2 properly: turn the provisional [S] items into confirmed or corrected design before production code depends on them.

## 3. Technical context

The spike reports `docs/spikes/S-1.md` to `S-8.md`; `DECISIONS.md`; every document with items marked [S].

## 4. Functional requirements

1. For each spike, update every affected document so that it states the confirmed value or the corrected design, and remove the [S] mark.
2. Add a dated entry in `DECISIONS.md` for each change of decision, with the reason and the report that supports it.
3. Update `RISK_REGISTER.md` (R-01, R-03, R-17, R-19 and any new risk), `DEPLOYMENT_GUIDE.md` (for example making a UPS a condition of sale) and the hardware facts in `REQUIREMENTS.md` (OPEN-01).
4. Record, in a short table in `docs/spikes/README.md`, the outcome of each spike (pass, fail, changed).
5. If any spike changed an approved decision, list it for the owner's explicit approval; do not apply architecture changes without it.

## 5. Scope

Documentation only.

## 6. Explicit exclusions

No production code. No change to approved decisions without the owner's approval recorded.

## 7. Dependencies

T-004, T-005, T-006, T-007, T-008, T-009, T-010, T-011.

## 8. Expected modules and files

The documents listed above; `docs/spikes/README.md`.

## 9. Implementation guidance

Quote the report's numbers exactly. Where a spike failed, propose the fallback already named in `TESTING_STRATEGY.md` section 5 and ask for approval in the pull request.

## 10. Database changes

None.

## 11. Acceptance criteria

- [ ] No [S] mark remains without an explanation.
- [ ] Each changed decision has a dated `DECISIONS.md` entry and owner approval.
- [ ] Documents do not contradict each other (the consistency check in the pull request lists what was compared).

## 12. Unit-test requirements

None.

## 13. Integration-test requirements

None.

## 14. Other test requirements

None.

## 15. Security considerations

None.

## 16. Failure-handling requirements

Not applicable.

## 17. Documentation updates

This ticket is the documentation update.

## 18. Completion conditions

Meets `docs/DEFINITION_OF_DONE.md`; the owner has approved any changed decision.
