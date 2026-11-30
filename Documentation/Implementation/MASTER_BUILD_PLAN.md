# PeopleFlow HR — Master Build Plan

> Status: **In progress — Foundation slice**
> Last updated: 2026-11-30
> Source of truth: `AGENTS.md` and the four documents in `Documentation/`.
> One invocation completes at most one coherent, verified vertical slice. Re-run `/build-peopleflow` to continue.

---

## 1. Baseline (recorded before implementation)

| Item | State |
|---|---|
| Repository contents | `AGENTS.md`, `README.md`, `BUILD_KIT_MANIFEST.md`, four product docs, `Documentation/Implementation/00_PRE_BUILD_GATE.md`, `.opencode/` kit. No solution, source, tests, or Git repository. |
| .NET SDK | 11.0.100 (MSBuild 18.12.2), Windows x64 |
| Workloads | maui, maui-windows, android, ios, maccatalyst, wasm-tools installed |
| Docker | Not installed |
| SQL Server | LocalDB instance `MSSQLLocalDB` (17.0.4025.3), currently stopped; `sqlcmd` available |
| NuGet | nuget.org reachable; Aspire 17.0.0, EF Core 11.0.0, Identity EF 11.0.0, xunit.v3 4.0.3 available |
| Aspire tooling | No Aspire project templates or `aspire` CLI installed; packages can be referenced directly |
| Git checkpoint | None — repository is not a Git worktree. No commits/branches/pushes are performed. |
| Starting build/test state | Nothing to build or test (empty repository) |

---

## 2. Operating rules

- Preserve all user files. Do not overwrite documentation decisions to fit shortcuts.
- Implement vertical slices that compile and are tested; no placeholder-only pages or fake success states in delivered paths.
- Enforce tenant isolation and authorization server-side; UI hiding is never authorization.
- Audit events are append-only through the application; no audit update/delete endpoints for normal roles.
- MAUI is employee-only; no HR administration, no bulk import, no mobile check-in/check-out.
- Do not build recruitment publishing/applicant intake or payroll.
- Synthetic data only; no real employee data.
- One slice per invocation; update this plan and the decision register before stopping.

---

## 3. Phase roadmap

### Phase 0 — Preflight, discovery, and decisions
- [x] Read `AGENTS.md` and all four product/technical/UI/theme documents in full.
- [x] Load all 12 PeopleFlow skills.
- [x] Inspect repository state, SDK, workloads, Aspire/Docker/SQL prerequisites, NuGet availability.
- [x] Record baseline build/test state (empty repository).
- [x] Create `MASTER_BUILD_PLAN.md`, `DECISIONS.md`, `AGENT_REPORTS/`.
- [x] Run three read-only specialist discovery passes.
- [ ] Resolve the decisions required by the first slice (identifier strategy, authentication foundation, UI stack) — see `DECISIONS.md`.
- Exit condition: first slice approved and unblocked.

### Phase 1 — Solution foundation and Aspire orchestration
- [x] `global.json`, `Directory.Build.props`, `Directory.Packages.props`.
- [x] `PeopleFlow.HR.sln` with the documented project boundaries (11 projects).
- [x] Domain/Application/Contracts/Infrastructure class libraries with dependency rules enforced.
- [x] API, Worker, Web (Blazor), Mobile (MAUI) projects that build.
- [x] ServiceDefaults (server) and MauiServiceDefaults (created; MAUI remains independent).
- [x] AppHost orchestrating API, Web, Worker and SQL Server (LocalDB developer-managed instance; Docker optional). Verified: dashboard starts.
- [x] Health/version endpoints and Aspire dashboard verified locally.
- Exit condition: solution restores/builds; AppHost starts with the available local SQL Server; no preview-only dependency is required for the product to run. **MET.**

### Phase 2 — Security and audit foundation
- [x] ASP.NET Core Identity user/role storage and authentication for the selected schemes (cookie + bearer via Smart scheme).
- [x] Company membership and server-derived tenant context; no trust in client-supplied CompanyId (TenantResolutionMiddleware validates membership).
- [x] Permission constants, authorization policies, and tenant-scoped query filtering via CompanyId.
- [x] Append-only audit event model + transactional audit writer + outbox hook for protected archive.
- [x] `Company`, `CompanyMembership`, `AuditEvent`, `AuditEventDetail`, `OutboxMessage` persistence with explicit configurations/indexes + initial migration.
- [x] Synthetic demo seed (company, HR, manager, department manager, 2 employees) using development-only configuration; no real data.
- [x] API: auth/session endpoints, `/api/v1/me`, company, audit events, health/version; Problem Details errors.
- [x] Unit tests (domain/application: 6), API integration tests (auth, tenant isolation, audit immutability: 5).
- Exit condition: auth, tenant isolation, audit append-only/transaction behavior, and build/tests verified with evidence. **MET for foundation scope.**

### Phase 3 — Core HR single-record operations
- [ ] Company/branch/department/job-position management with tenant scope and audit.
- [ ] Employee profile, contacts, contracts, documents, history; employee code unique per company.
- [ ] Create/edit/archive employee use cases, validation, optimistic concurrency, audit.
- [ ] API contracts + Blazor employee list/profile/create/edit slices; manager oversight visibility foundation.
- Exit condition: one complete employee workflow end-to-end with authorization, audit, tests, and UI states.

### Phase 4 — Smart Data Import (MVP differentiator)
- [ ] Secure quarantine storage, file signature/size/archive validation, malware-scan strategy.
- [ ] ImportBatch/File/Row/Mapping/Candidate/Issue/Decision persistence and provenance.
- [ ] Excel/CSV parsers in Worker; normalization; mapping suggestions; mapping templates.
- [ ] Duplicate candidate signals (no auto-merge), HR identity decisions, field-level source selection, manual values.
- [ ] Approval + idempotent transactional commit; partial commit summary; retry safety.
- [ ] Import wizard, mapping, review grid, duplicate comparison, field-source picker, commit preview (Blazor).
- Exit condition: 100-record synthetic multi-file batch completes without silent merge; provenance and idempotency proven by tests.

### Phase 5 — Attendance
- [ ] Attendance source/import batch/raw event/immutable source rows; idempotent re-import.
- [ ] Shift/schedule/policy/holiday/leave-aware daily calculation with timezone and overnight support.
- [ ] Exceptions, HR review, reasoned adjustments linked to raw events, period finalization/reopen audit.
- [ ] Attendance overview/import/review/adjustment UI and reports.
- Exit condition: defined synthetic export processed, exceptions reviewed, raw events preserved, period finalized and audited.

### Phase 6 — Leave management and employee ESS
- [ ] Leave types/policies/balances ledger; configurable approvals (no invented default approver).
- [ ] Requests, validation, approval/rejection/cancel, balance transactions, attendance integration.
- [ ] Blazor leave management; MAUI employee-only login/home/profile/attendance/leave/documents/notifications.
- Exit condition: employee can request leave and track status; own-data isolation proven; no check-in feature exists.

### Phase 7 — Performance management
- [ ] Cycles, templates, criteria, goals, self/manager assessment, HR review/finalization, development plans.
- Exit condition: end-to-end cycle with separate permissions and audit.

### Phase 8 — Oversight, reports, exports, hardening
- [ ] Manager oversight dashboard with filters, before/after diffs, review/flag/correction-request append-only actions.
- [ ] Export controls, audit, watermarking strategy; report trust labels.
- [ ] Final security, reliability, accessibility, localization, deployment-readiness checks.
- Exit condition: final cross-project quality review with evidence.

---

## 4. Current invocation — Slice 1: Foundation

**Scope:** Phase 1 plus the Phase 2 foundation (identity, tenant context, audit, database setup, seed, tests). Web/Mobile receive buildable shells and the shared theme foundation; no business pages are claimed complete.

**Explicitly out of scope for this invocation:** Core HR CRUD, import pipeline, attendance calculations, leave workflow, performance, recruitment, payroll, real file processing.

**Acceptance criteria:**
1. Solution and all documented projects exist, reference the correct layers, and build.
2. AppHost orchestrates API/Web/Worker/SQL using the available LocalDB instance without requiring Docker.
3. Authentication works for the chosen foundation scheme; unauthorized API calls are rejected.
4. Tenant context is derived server-side; a cross-tenant request is denied with evidence.
5. Audit events are written transactionally with a business mutation; no update/delete API exists.
6. Synthetic seed creates a demo company and role-scoped users without committing secrets.
7. Relevant unit/integration/security tests pass against LocalDB, or the exact environment blocker is recorded.
8. Web shell applies Light/Dark tokens and RTL/LTR direction; MAUI shell contains only employee-allowed navigation.
9. Plan, decisions, and agent reports are updated; no fake completion claims.

---

## 5. Verification log

| Date | Command | Result | Notes |
|---|---|---|---|
| 2026-11-30 | `dotnet --info` | Pass | SDK 11.0.100 |
| 2026-11-30 | `dotnet workload list` | Pass | MAUI/Android/iOS/MacCatalyst/wasm installed |
| 2026-11-30 | `docker --version` | Blocked | Docker not installed; AppHost must use LocalDB |
| 2026-11-30 | `sqllocaldb info MSSQLLocalDB` | Pass | Instance present, stopped |
| 2026-11-30 | `dotnet package search ...` | Pass | Aspire 17.0.0 / EF 11.0.0 available |
| 2026-11-30 | `git status` | N/A | Not a Git repository; no checkpoint |
| 2026-11-30 | `dotnet build PeopleFlow.HR.sln` | Pass | 0 errors, 0 warnings |
| 2026-11-30 | `dotnet run` (Api) | Pass | Health=Healthy; /api/v1/version OK; seed applied |
| 2026-11-30 | `dotnet run` (Web) | Pass | HTTP 200 |
| 2026-11-30 | `dotnet run` (AppHost) | Pass | Aspire dashboard started; resources orchestrated |
| 2026-11-30 | Domain.Tests | Pass | 3/3 |
| 2026-11-30 | Application.Tests | Pass | 3/3 |
| 2026-11-30 | Api.IntegrationTests | Pass | 5/5 |
| 2026-11-30 | `dotnet format --verify-no-changes` | Pass | Exit 0 |

*(Implementation verification entries are appended as slices complete.)*

---

## 6. Next command

After this invocation completes, run the same command to continue with the next unblocked slice:

```text
/build-peopleflow
```
