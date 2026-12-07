---
name: 'Domain rules'
description: 'Money, quantity, cost, pricing, returns, credit and cash rules'
applyTo: 'src/Pos.Domain/**,src/Pos.Application/**'
---
# Domain and application code

- Read `DOMAIN_RULES.md` first. The worked examples are tests you must write with the exact numbers.
- Domain code is pure: no I/O, no clock, no database, no logging of secrets. Inputs and outputs are plain types.
- Use the money, quantity and cost types. Never `float` or `double`. `decimal` for calculation, integers for storage. Checked arithmetic. Round only through the central rounding function and only at the listed points.
- Model results explicitly: a rejected return, an overpayment or an authorization failure is a typed result, not an exception.
- Application use cases: one transaction through `IUnitOfWork`; call `IAuthorizationService.Require` first; write the audit row in the same transaction; accept an idempotency key where `DATABASE_DESIGN.md` section 4 says so.
- Recompute totals in the domain. Never trust totals sent from the UI.
- If a rule is unclear, stop and ask on the issue.
