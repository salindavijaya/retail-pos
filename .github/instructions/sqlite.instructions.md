---
name: 'SQLite and migrations'
description: 'Schema, SQL, triggers, repositories and migrations'
applyTo: 'src/Pos.Infrastructure.Sqlite/**,**/*.sql'
---
# SQLite code

- Read `DATABASE_DESIGN.md` first. STRICT tables; no REAL column; integer money, quantity and cost with the `_minor`, `_milli`, `_e4`, `_bp` suffixes.
- Every connection sets WAL, `synchronous=FULL` and `foreign_keys=ON`. Take the write lock at the start of each transaction (immediate). Never hold a transaction across I/O.
- Explicit, parameterized SQL only; never concatenate values into SQL; no ORM change tracking. All SQL lives in this project.
- Posted tables are append-only: add triggers that abort UPDATE and DELETE, and test them. Never write an UPDATE or DELETE against them in application code.
- Migrations are forward-only and numbered, recorded with a checksum, additive in R1 (never drop or reinterpret a column), and tested from empty and from each released fixture.
- The database never multiplies two stored numbers; it sums already-rounded cents.
- Keep the reconciler in step with every schema change.
