# PeopleFlow HR — Decision Register

> Status: Living document. Each decision records options, recommendation, trade-offs, and whether it blocks the current slice.
> Statuses: `Resolved`, `Deferred`, `Blocks Current Slice`.
> Product/technical decisions in the four `Documentation/` files outrank this register. A decision here never overrides an approved product invariant.

---

## D-001 — Entity identifier strategy

- **Status:** Blocks Current Slice (migrations)
- **Required before:** First database migration.
- **Options:**
  1. `Guid` (recommended): globally unique, safe to expose in URLs, simplifies import provenance and future distribution/merge scenarios. Cost: 16 bytes, slightly larger indexes, non-sequential insert fragmentation unless `NEWSEQUENTIALID()`/app-generated sequential GUIDs are used.
  2. `long`/`bigint`: compact and index-friendly, simple ordering. Cost: enumerable IDs, harder cross-system merge, requires care in import provenance.
- **Recommendation:** `Guid` generated application-side (or SQL `NEWSEQUENTIALID()`), applied consistently to tenant-owned aggregates and audit events. Composite unique indexes such as `(CompanyId, EmployeeCode)` remain mandatory.
- **Blocking impact:** The foundation `DbContext`, entity base types, and initial migration cannot be finalized without this choice.
- **Decision:** Resolved — `Guid` (application-generated, sequential where practical). Composite unique indexes such as `(CompanyId, EmployeeCode)` remain mandatory.

## D-002 — Authentication foundation and production identity provider

- **Status:** Resolved
- **Required before:** Identity implementation and any mobile authentication.
- **Options:**
  1. ASP.NET Core Identity + server-managed cookie for Blazor (BFF) and built-in Identity bearer tokens for MAUI development; defer a full OIDC provider to production hardening. Pros: no custom cryptography, fastest safe foundation, standard ASP.NET Core. Cons: bearer tokens are not a full OIDC Authorization Code + PKCE flow; production MAUI identity still needs an approved OIDC provider.
  2. OpenIddict self-hosted OIDC now. Pros: standards-based Authorization Code + PKCE for MAUI, self-contained. Cons: extra packages/configuration, more moving parts in the first slice.
  3. Microsoft Entra ID. Pros: production-grade MFA/conditional access. Cons: requires tenant/app registration, credentials, and external configuration; not available offline.
- **Recommendation:** Option 1 for the foundation, with the API authentication pipeline designed to add an OIDC scheme later. Record production OIDC as a deferred hardening decision. Do not implement custom token generation.
- **Blocking impact:** The API authentication schemes, Web login flow, seed users, and test harness depend on this.
- **Decision:** Resolved — ASP.NET Core Identity with `Identity.Application` cookie (Blazor BFF) and `Identity.Bearer` token (MAUI dev), unified under a Smart policy scheme. Production OIDC provider deferred to hardening (D-013). No custom token generation.

## D-003 — Blazor render mode, BFF boundary, and component library

- **Status:** Resolved
- **Required before:** Web UI implementation.
- **Options:**
  1. Interactive Server + server-managed cookie/BFF + **MudBlazor** (recommended): mature data grid/forms, RTL and dark-theme support, single library, server-side auth keeps tokens off the browser. Cons: third-party dependency and styling overrides needed to match PeopleFlow tokens exactly.
  2. Interactive Server + **Fluent UI Blazor**: Microsoft-aligned design/accessibility; grid/advanced data scenarios less mature. Cons: more custom work for dense HR grids.
  3. WebAssembly + OIDC: richer client interactivity; token handling, CSRF/CORS, and BFF complexity increase. Not recommended for the first release.
  4. Custom CSS-only component layer: complete token control; significantly more work for grids/forms/accessibility.
- **Recommendation:** Interactive Server with a server-managed cookie/BFF boundary and MudBlazor as the single component library, themed through PeopleFlow semantic tokens. Do not mix component libraries.
- **Blocking impact:** Web project scaffolding can be render-mode-neutral, but the app shell, login page, and any real data grid depend on this.
- **Decision:** Resolved — Blazor Interactive Server with a server-managed cookie/BFF boundary and MudBlazor as the single component library, themed through PeopleFlow semantic tokens. No mixing of component libraries.

## D-004 — Aspire orchestration without Docker

- **Status:** Resolved
- **Decision:** AppHost orchestrates API, Web, Worker and a developer-managed SQL Server connection string pointing at `MSSQLLocalDB` for local development. Docker is optional, not required. The AppHost must not hardcode machine-specific paths; use `ConnectionStrings:peopleflowdb` from AppHost configuration/user-secrets with a safe local default documented in `appsettings.Development.json` (no secrets committed).
- **Rationale:** Docker is unavailable in the current environment; the technical document explicitly allows a developer-managed SQL Server instance. Aspire orchestration remains the development model.
- **Verification:** AppHost starts and the API/Worker connect to LocalDB; dashboard shows resources. If LocalDB cannot be started, record the exact blocker.

## D-005 — MAUI/Aspire integration

- **Status:** Resolved
- **Decision:** MAUI remains independently buildable and runs against a configurable API base URL. Do not make the solution depend on preview-only Aspire MAUI orchestration. `PeopleFlow.MauiServiceDefaults` is created only if the installed templates/packages work without destabilizing the build; otherwise the MAUI app uses standard `HttpClient` configuration and secure storage.
- **Rationale:** Documented preview constraint; product must run without preview-only behavior.

## D-006 — Multi-tenancy model

- **Status:** Resolved
- **Decision:** Shared SQL Server database with `CompanyId` on tenant-owned records. Tenant context is derived from the authenticated user's active `CompanyMembership` on the server; client-supplied `CompanyId` is never trusted. EF Core global query filters are defense-in-depth only. Composite unique indexes (e.g., `(CompanyId, EmployeeCode)`) and composite tenant-consistent relationships are required where practical. Background jobs carry explicit tenant context.
- **Rationale:** Documented initial strategy; portfolio MVP.

## D-007 — Audit integrity and append-only behavior

- **Status:** Resolved (foundation); protected archive Deferred
- **Decision:** Audit events and details are written through an explicit `IAuditWriter` inside the same transaction as the business mutation. No product API exposes update/delete for audit events. Manager review/flag/correction-request actions are separate append-only `AuditReviewAction` records. Hash chaining and an independently protected archive/outbox delivery are part of the design; the foundation implements the transactional writer, hash-chain fields, and outbox hook, with external protected storage deferred until the hardening phase. Hash chaining alone is not claimed as complete tamper-proofing.
- **Rationale:** Documented audit requirements; avoids overclaiming.

## D-008 — Local development seed and credentials

- **Status:** Resolved
- **Decision:** Seed a synthetic demo company (`PeopleFlow Demo Co`), one HR specialist, one HR/oversight manager, one department manager, and two employees. Development-only passwords come from user-secrets/environment configuration, never committed source. Seed is idempotent and runs only in Development/Test. No real employee data. Tests create their own isolated tenant data.
- **Rationale:** Documented requirement for a local demo seed without known committed passwords.

## D-009 — Integration test database

- **Status:** Resolved
- **Decision:** Use SQL Server LocalDB (`MSSQLLocalDB`) for relational integration tests when available. Do not substitute EF Core InMemory for relational behavior. If LocalDB is unavailable, integration tests must fail/skip with an explicit environment message rather than silently passing. Each test run uses a uniquely named database and cleans it up; never touch a shared/production database.
- **Rationale:** Technical testing requirements; current environment has LocalDB but no Docker.

## D-010 — Secure file storage, malware scanning, and retention

- **Status:** Deferred (blocks Smart Data Import slice)
- **Required before:** Any real uploaded file processing.
- **Recommendation:** Private quarantine storage outside web root, server-generated keys, extension + signature allowlist, size/row/archive-expansion limits, parser isolation, a documented malware-scanning integration or explicit local substitute, retention policy per data category, and no real employee files during development. Ask the user for the retention/jurisdiction decision before accepting real files.

## D-011 — Attendance file format and calculation rules

- **Status:** Deferred (blocks Attendance slice)
- **Required before:** Attendance import/calculation.
- **Recommendation:** Obtain at least one synthetic sample export from the intended device/system or approve a generic CSV schema; define timezone, workweek, overnight shifts, breaks, grace/rounding, missing-punch handling, and period close/reopen rules before implementing calculations. Source events remain immutable.

## D-012 — Leave policy and approval flow

- **Status:** Deferred (blocks Leave slice)
- **Required before:** Leave balances/approvals.
- **Recommendation:** Define the first demo policy (accrual, opening balance, carry-over, negative balance, partial days, holidays, cancellation, unpaid leave) and a configurable approval flow. Do not invent a default approver.

## D-013 — Retention, jurisdiction, and production hardening

- **Status:** Deferred (blocks production/real-company pilot)
- **Required before:** Real employee data or production deployment.
- **Recommendation:** Legal/privacy review, tenant-isolation threat model, protected audit archive, key management, backup restore test, monitoring/incident response, sensitive audit visibility, exports, and data-subject workflows.

## D-014 — Solution/project naming and target framework

- **Status:** Resolved
- **Decision:** Use `PeopleFlow.HR.sln` and the documented project names. Target `net11.0` for server/class libraries (installed SDK 11.0.100; Aspire 17/EF 11 align with .NET 11). MAUI targets the installed MAUI TFMs; the Windows target is verified in this environment, and Android/iOS/MacCatalyst are built only when their platform tooling is available. Record any target that is not verified rather than claiming it passed.
- **Rationale:** Installed SDK and package compatibility; the technical document permits aligning to the selected SDK.

## D-015 — Foundation API surface

- **Status:** Resolved (foundation scope)
- **Decision:** The foundation exposes only: health/readiness, version, authentication/session endpoints for the selected scheme, `/api/v1/me` (identity + active company memberships), and a company-context endpoint. Employee/import/attendance/leave endpoints are deferred to their slices. All errors use RFC 7807 Problem Details with a safe error code and correlation ID. No fake business endpoints.

## D-016 — Authorization model

- **Status:** Resolved
- **Decision:** Permission constants grouped by module (e.g., `Employees.View`, `Imports.Commit`, `Audit.View`) plus resource scope (own employee, department, company, platform). Policies require permission and active company membership. Role names alone are insufficient. Employee self-service endpoints derive the employee ID from the authenticated identity.

---

## Decision workflow

1. A decision marked `Blocks Current Slice` must be resolved or explicitly deferred with a safe, documented default before the dependent code is written.
2. High-impact product rules (identity strategy, auth provider, UI library, attendance rules, leave rules, retention) are never guessed silently.
3. When a decision changes, update this register and the affected documentation; do not rewrite approved decisions to fit a shortcut.
