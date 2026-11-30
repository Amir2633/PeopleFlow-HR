# PeopleFlow HR — Pre-build Decision Gate

Use this checklist before implementation. Do not require every future product decision to be resolved before starting the foundation. Mark each item `Resolved`, `Deferred`, or `Blocks Current Slice` in `DECISIONS.md`.

## Required before the first code slice

- [ ] Confirm the repository root and preserve an existing Git worktree; make a user-controlled backup/commit before substantial automated edits.
- [ ] Confirm installed .NET SDK and workloads, including MAUI workloads required by the target platform.
- [ ] Confirm Aspire CLI/templates/package compatibility and whether Docker Desktop or another SQL Server instance is available.
- [ ] Confirm the intended solution and project names match `PeopleFlow.HR.sln` and the documented project boundaries, or record the approved naming adjustment.
- [ ] Confirm a database identifier strategy (`Guid` or `long`) before creating the first migrations; apply it consistently.
- [ ] Confirm the initial MVP boundary: Foundation, Core HR, Smart Data Import (Excel/CSV), and Audit/Manager Oversight. Later modules remain planned, not silently pulled into the first slice.

## Required before the Web UI slice

- [ ] Select one Blazor component library (do not mix component libraries by default). Candidate options include Fluent UI Blazor and MudBlazor; compare data-grid, form, RTL, theme, accessibility, and .NET 10 compatibility before locking one.
- [ ] Confirm Blazor render mode and the browser-to-API authentication boundary (for example, Interactive Server with a BFF-style server-managed session).
- [ ] Confirm the canonical font packages/licensing and how Arabic/English assets are loaded.

## Required before authentication is production-ready

- [ ] Select the OIDC/OAuth identity provider for MAUI and any external clients.
- [ ] Define local-development authentication separately from production identity.
- [ ] Define account recovery, MFA policy, token lifetime/revocation, employee-account linking, and company membership lifecycle.

## Required before processing real uploaded files

- [ ] Confirm private quarantine/storage location and access policy.
- [ ] Define file extension/signature allowlist, maximum file size, archive expansion limits, and parser isolation.
- [ ] Select and verify a malware-scanning integration or documented local development substitute.
- [ ] Define retention/deletion rules for source files, extracted drafts, CVs, IDs, and export artifacts.
- [ ] Confirm backups and recovery behavior for uploaded evidence.

## Required before the Attendance slice

- [ ] Obtain at least one synthetic sample export from the first intended attendance device/system, or approve a generic CSV schema.
- [ ] Define timezone handling, workweek, overnight shifts, breaks, grace period, late/early rounding, missing-punch handling, and period close/reopen rules.
- [ ] Confirm that source events remain immutable and corrections are stored separately with reason and actor.

## Required before the Leave slice

- [ ] Define the first demo leave policy: accrual, opening balance, carry-over, negative balance, partial days/hours, holidays, cancellation, and unpaid leave.
- [ ] Define the first demo approval flow. Keep it configurable, but do not invent the default approver.

## Required before production or real-company pilot

- [ ] Confirm first launch jurisdiction(s) and obtain appropriate legal/privacy review for employee data, national IDs, contracts, retention, and deletion/anonymization.
- [ ] Finalize tenant-isolation threat model, protected audit archive, key management, backup restore test, monitoring, incident response, and operational access policy.
- [ ] Review all sensitive audit visibility permissions, exports, and data-subject workflows.

## Implementation rule

A deferred decision blocks only the phase that depends on it. For example, an unknown leave accrual rule must not block creating the solution or building Core HR. Use synthetic data until the relevant security and retention controls are implemented. If a decision blocks the next slice, present a concise recommendation and ask one focused question rather than guessing.

---

## Gate status — 2026-11-30

| Gate item | Status | Evidence / decision |
|---|---|---|
| Repository root and safe checkpoint | **Recorded risk** | Root is `D:\test Project\PeopleFlow`. Not a Git repository; no checkpoint exists. No commits/branches/pushes will be created automatically. Existing docs preserved. |
| .NET SDK and workloads | **Resolved** | .NET SDK 11.0.100; MAUI/maui-windows/android/ios/maccatalyst/wasm-tools installed. |
| Aspire/Docker/SQL availability | **Resolved** | Docker absent; LocalDB `MSSQLLocalDB` present (stopped); NuGet reachable; Aspire 17.0.0 packages available. AppHost will use a developer-managed LocalDB connection string (D-004). |
| Solution/project names | **Resolved** | `PeopleFlow.HR.sln` and documented project names (D-014). |
| Database identifier strategy | **Resolved** | D-001 resolved: `Guid`. Initial migration created. |
| Initial MVP boundary | **Resolved** | First slice is Foundation only; Core HR/Import/Attendance/Leave/Performance remain planned (MASTER_BUILD_PLAN.md). |
| Blazor component library | **Resolved** | D-003 resolved: MudBlazor. |
| Blazor render mode/BFF | **Resolved** | D-003 resolved: Interactive Server + BFF. |
| Fonts/licensing | **Deferred** | Use bundled open-source Cairo/IBM Plex Sans Arabic + Inter assets or system fallbacks; confirm licensing before shipping. |
| OIDC provider for MAUI | **Deferred** | D-002 covers the foundation scheme; production OIDC is deferred to hardening. |
| Local-development authentication | **Resolved** | D-002 resolved: ASP.NET Core Identity cookie + bearer via Smart scheme. |
| Account recovery/MFA/token policy | **Deferred** | Production hardening; not required for the synthetic local foundation. |
| File quarantine/storage policy | **Deferred** | Blocks Smart Data Import (D-010). |
| File allowlist/limits/parser isolation | **Deferred** | Blocks Smart Data Import (D-010). |
| Malware scanning | **Deferred** | Blocks real file processing (D-010). |
| Retention/deletion rules | **Deferred** | Blocks real files and production (D-013). |
| Backup/recovery | **Deferred** | Production hardening (D-013). |
| Attendance sample export/rules | **Deferred** | Blocks Attendance slice (D-011). |
| Attendance immutability | **Resolved design** | Raw events immutable; adjustments are separate audited records (D-007, attendance skill). |
| Leave policy/approval flow | **Deferred** | Blocks Leave slice (D-012). |
| Jurisdiction/legal review | **Deferred** | Blocks production/real-company pilot (D-013). |

**Current-slice blockers:** D-001 (identifier), D-002 (auth foundation), D-003 (Web shell only). These require user confirmation before dependent code is written; independent solution scaffolding may proceed only where it does not lock them in.
