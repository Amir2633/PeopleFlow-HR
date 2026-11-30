---
name: efcore-sqlserver-multitenancy
description: Design PeopleFlow SQL Server schema and EF Core persistence with tenant isolation, safe migrations, data integrity, history and concurrency.
---

# EF Core + SQL Server for PeopleFlow

Use when creating entities, DbContext configuration, relationships, indexes, migrations or queries.

## Modeling rules

- Model business concepts explicitly; avoid a giant employee table for unrelated repeating data.
- Keep Domain entities independent from EF Core where practical; use `IEntityTypeConfiguration<T>` in Infrastructure.
- Configure keys, foreign keys, delete behavior, decimal precision, max lengths and indexes explicitly.
- Use UTC for system event timestamps. Store company time-zone settings and apply local-time rules for attendance/schedules.
- Use appropriate date/time types and be explicit about time-zone conversion for actual instants.
- Use `rowversion` or another concurrency token for records multiple HR users may edit.

## Multi-tenancy

1. Add `CompanyId`/tenant ownership to company-scoped records.
2. Enforce tenant scope in Application queries/commands; EF global query filters are defense-in-depth, not the only boundary.
3. Use composite unique indexes such as `(CompanyId, EmployeeCode)`.
4. Ensure foreign-key relationships cannot connect records across companies; use composite constraints where required.
5. Never derive trusted tenant context from a request body.
6. Test cross-company reads, writes, relationships and ID substitution.

## Integrity, retention and history

- Avoid cascading deletion of employees into contracts, attendance, leave, source files or audit history.
- Prefer archive/status transitions.
- Keep raw attendance events separate from calculated daily summaries and adjustments.
- Link import batches/files/rows to records created or updated from them.
- Keep field-level provenance for important imported employee values.
- Store audit events as append-only from the application's perspective.
- Protect sensitive fields and avoid unnecessary duplication of personal data.

## Import and audit consistency

- Commit approved import records and audit events in a reliable transaction boundary.
- For multi-transaction side effects, use an outbox/durable mechanism; never fire-and-forget audit writes.
- Make import commits idempotent.
- Use stable source identifiers or fingerprints as duplicate signals, not proof of identity.

## Migrations

1. Inspect the current model and migration history.
2. Generate migrations from the correct project/startup project.
3. Review generated SQL for unintended drops, data loss or cross-tenant changes.
4. Never solve migration trouble by casually deleting production data or dropping a database.
5. Include backfill/rollback considerations for critical table changes.
6. Test from an empty database and from the previous schema version.

## Query performance

Index real filters such as CompanyId, EmployeeCode, dates, status, department and foreign keys. Avoid N+1 queries, project directly into DTOs, paginate large datasets and avoid loading document blobs in ordinary list queries.
