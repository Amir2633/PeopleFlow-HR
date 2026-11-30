---
name: dotnet-testing-quality-gates
description: Plan and implement PeopleFlow unit, integration, API, tenant-isolation, import, audit, security and UI regression tests before declaring features complete.
---

# PeopleFlow .NET Testing and Quality Gates

Use whenever implementing a feature or changing business rules, schema, APIs, authorization, imports or UI workflows.

## Test pyramid

- Unit tests: domain invariants, calculations, validators and matching rules.
- Application tests: use-case behavior and authorization decisions.
- Integration tests: EF Core/SQL Server persistence, transactions, migrations and API behavior.
- Contract/API tests: request validation, status codes and response schemas.
- UI/component tests: critical Blazor/MAUI flows where practical.
- Security tests: tenant isolation, IDOR, authorization, file handling and audit immutability.

## Critical PeopleFlow scenarios

### Multi-tenancy
- Company A cannot read/update/archive/link Company B records.
- Changing an ID in URL/body does not bypass tenant scope.
- Cross-tenant foreign-key relationships are rejected.

### Smart Import
- Multiple files stage correctly.
- Mapping/normalization preserve original values.
- Conflicts/possible duplicates never auto-merge.
- HR source choices are stored per field.
- Only HR approval commits official data.
- Re-running a batch is idempotent.
- Malformed/malicious files are rejected safely.

### Attendance
- Raw events remain unchanged after adjustments.
- Duplicate imports do not double-count punches.
- Approved leave/holidays are considered before absence results.
- Overnight shifts and timezone conversion work.
- HR corrections create audited adjustments.
- Finalized periods cannot be silently rewritten.

### Audit and permissions
- Important successful mutations produce audit events.
- Mutation and audit commit reliably together or via durable outbox.
- Unauthorized audit update/delete is rejected.
- Manager sees only permitted company/scope and fields.
- Export and sensitive-access events are recorded.
- Logs do not expose secrets/excessive personal data.

### Employee mobile
- Employee sees only own data.
- Mobile app has no check-in/check-out feature.
- Leave submission/status work with API validation.
- Logout clears sensitive cached data.

## Quality gates

Before completing a feature:
1. Build affected projects.
2. Run relevant unit tests.
3. Run integration tests for persistence/API changes.
4. Review migrations and generated SQL.
5. Check authorization and tenant scope.
6. Check audit behavior for mutations.
7. Check errors, cancellation and retry/idempotency.
8. Update docs/tests if business behavior changed.

Report the exact commands run and actual results. Never claim tests passed if not executed. Do not weaken/delete tests merely to get a green build; explain failures and fix the underlying issue.
