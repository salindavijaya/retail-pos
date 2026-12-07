---
name: 'Tests'
description: 'Test conventions and evidence'
applyTo: 'tests/**'
---
# Tests

- Follow `TESTING_STRATEGY.md`. Test names describe behaviour.
- Golden vectors from `DOMAIN_RULES.md` use the exact numbers given.
- Money, stock, credit and cash code needs property-based tests with random histories, and every integration scenario ends with the reconciler.
- Integration tests use a real temporary SQLite database and apply the real migrations.
- Inject failures at each step of a transaction and assert that nothing is half-applied.
- Use synthetic data only. Never delete, skip or weaken a test to make the build pass; never report a test as passing unless it ran and passed.
