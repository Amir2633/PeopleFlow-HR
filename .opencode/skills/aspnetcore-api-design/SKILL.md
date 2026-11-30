---
name: aspnetcore-api-design
description: Design and implement secure ASP.NET Core Web API endpoints and contracts for PeopleFlow Web and employee mobile clients.
---

# ASP.NET Core API Design

Use for endpoints, DTOs, validation, authentication/authorization, pagination, errors and API versioning decisions.

## API principles

- API is the only business-data entry point for Blazor and MAUI. Clients never connect directly to SQL Server.
- Use request/response DTOs; never expose EF entities.
- Keep endpoints resource-oriented and consistent.
- Use async I/O and cancellation tokens.
- Use a consistent Problem Details error shape and appropriate status codes.
- Validate at the API boundary and enforce business rules again in Application/Domain.
- Paginate/filter/sort large employee, attendance, audit and import lists.
- Do not return sensitive fields by default.

## Security and multi-tenancy

1. Authenticate every non-public endpoint.
2. Authorize by permission and resource scope, not by hiding UI controls.
3. Resolve tenant context from trusted authenticated membership, not a client-supplied `CompanyId` alone.
4. Scope every query and command to the active tenant.
5. Verify ownership of referenced EmployeeId, ImportBatchId, FileId and other IDs.
6. Prevent insecure direct object reference (IDOR).
7. Never trust role names or tenant identifiers supplied in request bodies.
8. Apply appropriate rate limits and upload/export size limits.

## Contracts and behavior

- Use explicit DTOs such as `CreateEmployeeRequest`, `EmployeeSummaryResponse`, `AttendanceAdjustmentRequest`.
- Do not let clients set internal status fields directly; implement controlled state transitions.
- Use idempotency keys/stable source event identifiers where retries could duplicate records.
- Use optimistic concurrency for shared editable records.
- Return a correlation/trace identifier for investigation.

## PeopleFlow rules

- Official employee creation/update from imports requires HR resolution and approval.
- Duplicate matches are suggestions, never automatic merges.
- Employee mobile access is limited to the authenticated employee's own permitted ESS data.
- There is no mobile check-in/check-out endpoint.
- Raw attendance events are immutable through ordinary APIs; corrections create adjustment records.
- Manager oversight endpoints enforce manager scope and sensitive-data permissions.
- Import/export endpoints create audit records and preserve provenance.

## Upload APIs

- Stream files to quarantine storage; do not load arbitrarily large files into memory.
- Enforce file count, size, signature/type and archive expansion limits.
- Generate server-side storage keys; never use user filenames as storage paths.
- Return an import batch ID/status, not parsed sensitive content in upload response.
- Never execute macros, embedded scripts or document instructions.

## Tests

Cover unauthenticated/forbidden access, cross-tenant ID access, invalid payloads, not-found, concurrency conflicts and idempotent retries where relevant.
