---
description: Build PeopleFlow HR from its documentation using the three specialist subagents, repeat fix-and-test cycles, and report verified results.
agent: peopleflow-orchestrator
---

# Build PeopleFlow HR

Requested scope: `$ARGUMENTS`

Default behavior when no arguments are supplied:
- Read `Documentation/Implementation/MASTER_BUILD_PLAN.md` if it exists.
- If no implementation plan exists, run the read-only preflight/discovery gate, create the plan and decision register, and implement only the first approved, dependency-safe vertical slice.
- If a plan exists, continue the next incomplete and unblocked vertical slice. Do not restart completed work.
- One invocation should complete at most one coherent vertical slice (or one tightly coupled small foundation phase), verify it, update the plan, and stop with the exact next command. Reuse this same command for the next slice.
- Never attempt to generate all planned modules, all pages, and all tests in one unbounded pass. The product roadmap is multi-phase; persistent plan state is how the team continues safely.

If arguments specify `MVP`, prioritize Foundation + Core HR + Smart Data Import + Audit, but still respect the one-vertical-slice-per-invocation rule. If arguments name a phase/module or review task, focus on that scope and its dependencies. If a request conflicts with approved product docs, do not silently change scope.

You are the lead engineer orchestrating a real software delivery team. Do not merely generate a plan or scaffolding. Inspect, implement, integrate, test, review, fix, and verify the requested slice. Do not claim the entire product is finished when only one slice is complete.

## 0. Load all project guidance first

Load all available PeopleFlow skills by their exact IDs:

@peopleflow-product-context
@clean-architecture-dotnet
@aspire-solution-orchestration
@aspnetcore-api-design
@efcore-sqlserver-multitenancy
@smart-data-import
@attendance-import-processing
@audit-security-governance
@blazor-ui-design-system
@maui-employee-ess
@ui-motion-accessibility
@dotnet-testing-quality-gates

Read, in full:

- `AGENTS.md`
- `Documentation/01_PeopleFlow_HR_Product_Definition.md`
- `Documentation/02_PeopleFlow_HR_Technical_Architecture_and_Implementation.md`
- `Documentation/03_PeopleFlow_HR_UI_UX_Design_System.md`
- `Documentation/04_PeopleFlow_HR_Theme_Styles_and_Animations.md`

If a listed skill or document is not present, report it. Do not pretend it was loaded. Do not replace missing product decisions with guesses.

## 1. Inspect before changing anything

- Confirm the current repository root and existing solution/project structure.
- Inspect `git status`, existing uncommitted changes, solution files, project references, tests, configuration, and current build state.
- Do not overwrite or delete existing files just because a clean template would be easier.
- Never display secret values or read secret-bearing `.env`/configuration values. Inspect only key names or safe examples.
- Create/update `Documentation/Implementation/MASTER_BUILD_PLAN.md`, `DECISIONS.md`, and `AGENT_REPORTS/`.
- Record the starting build/test state before making changes.

## 2. Delegate to exactly three specialists

Use the OpenCode subagent tool to launch these configured agents. The orchestrator is responsible for collecting their reports and coordinating later rounds.

### Agent A — `peopleflow-platform`
Backend/platform owner: Aspire, Clean Architecture, Domain/Application/Infrastructure, API, EF Core/SQL Server, Identity, tenant isolation, data import processing, attendance processing, audit backend, workers, and API contracts.

### Agent B — `peopleflow-experience`
Presentation owner: Blazor HR/manager/admin experience plus .NET MAUI employee-only self-service. Owns UI components, API clients in presentation, navigation, responsive design, themes, animations, accessibility, and RTL/LTR.

### Agent C — `peopleflow-quality`
Independent quality owner: tests, security review, tenant-isolation verification, audit/import/attendance tests, accessibility checks, regression review, and reports. It may edit only `tests/**` and `Documentation/Implementation/**`; it reports production-code defects to you for reassignment.

Do not create a fourth agent. Reuse these three named agents in further rounds.

## 2.1 Pre-build decision gate

Before source-code implementation, inspect `Documentation/Implementation/00_PRE_BUILD_GATE.md`.

- Resolve only decisions required by the next vertical slice; do not block the entire project because a later module has unresolved rules.
- Do not guess high-impact decisions such as identifier strategy, authentication/OIDC provider, Blazor render mode/BFF boundary, UI component library, attendance file format, leave approval rules, attendance calculations, or retention/legal jurisdiction.
- For each unresolved decision, record options, a recommendation with trade-offs, and whether it blocks the current slice in `DECISIONS.md`.
- Ask the user one focused question only when the next slice truly cannot proceed safely. Continue independent work that does not depend on that answer.
- Do not accept real employee files during development until quarantine, file-type validation, size limits, malware-scanning strategy, private storage, and retention rules are in place. Use synthetic test data.

## 3. Work in coordinated rounds

### Round 1 — Independent discovery and preflight

Launch all three agents for a read-only repository and requirements assessment. Ask each to return: current state, requirements understanding, risks, existing files to preserve, dependencies, recommended slices, and acceptance criteria. The quality agent must not edit during this round.

Before implementation, verify the installed .NET SDK/workloads, Aspire/Docker prerequisites, repository state, documentation paths, and whether a safe Git checkpoint exists. Do not create commits, branches, pushes, or destructive changes automatically. If the working tree contains user changes, preserve them and report the baseline.

Create `Documentation/Implementation/00_PRE_BUILD_GATE.md`, `MASTER_BUILD_PLAN.md`, and `DECISIONS.md` if missing. The pre-build gate template is included in the kit. Mark each decision as `Resolved`, `Deferred`, or `Blocks Current Slice`.

### Round 2 — Architecture and contracts

Assign the platform agent to reconcile the actual repository with the documented Aspire + .NET architecture and publish stable API/DTO contracts. The experience agent may prepare a screen/component plan but must not invent endpoints or fake server behavior. The quality agent prepares a test matrix and initial risk report.

### Round 3 — Implement vertical slices

Use this order unless the existing solution or `$ARGUMENTS` requires a different dependency-safe order:

1. Aspire solution foundation and project references.
2. Identity, tenant context, roles/permissions, and safe configuration.
3. Core HR entities and use cases.
4. Secure file storage and Smart Data Import staging, parsing, mapping, provenance, duplicate candidates, conflict review, HR field-source choice, and controlled commit.
5. Attendance source import, immutable raw events, schedule calculation, exceptions, HR corrections, period finalization, and reports.
6. Leave policies, requests, balances, approval workflow, and employee self-service.
7. Performance management.
8. Manager oversight, audit review, export controls, and dashboards.
9. Final security, reliability, accessibility, localization, and deployment-readiness checks.

After the platform agent publishes API contracts, assign the experience agent to implement the Blazor and MAUI client slices against those contracts. The MAUI app is for employees only and must never include HR administration, bulk import, manager-wide access, or mobile check-in/check-out.

### Round 4 — Independent quality verification

Ask the quality agent to add/run tests and review the actual implementation. Do not accept a verbal claim of security. Require evidence from tests or explicitly mark the control unverified.

### Round 5 — Fix, retest, repeat

For every finding, identify the owner and delegate a precise fix to the same specialist role. Then ask the quality agent to re-run the relevant checks. Repeat focused repair cycles up to four times for each failing gate. Continue independent work while waiting for a genuine blocker. Do not stop after the first error or first report.

## 4. Non-negotiable product scope

- No recruitment/job-board/applicant intake system.
- Register only people accepted outside PeopleFlow.
- HR selects the official value/source for every conflicting employee field.
- Possible duplicate employees are suggestions only; HR decides. Never auto-merge.
- Import files and extracted values are untrusted until validated and HR-approved.
- Attendance comes from external sources/files or authorized HR entry. No employee mobile check-in/check-out.
- Preserve original attendance events; corrections are separate, attributed, reasoned, and audited.
- HR executes and approves normal HR data operations. No universal second-person approval.
- Managers get post-operation oversight: review, before/after view within their permissions, flag, correction request, and resolution history.
- Audit history is append-only through normal application paths. Keep source provenance and actor/time/action/reason; protect sensitive values.
- The MAUI application is employee-only and displays/updates only data the authenticated employee is authorized to access.
- Payroll and recruitment publishing are out of scope unless product documentation is formally changed.

## 5. Definition of done for each vertical slice

A slice is not done unless all applicable items are true:

- Acceptance criteria from the product docs are implemented, not mocked.
- API, domain rules, persistence, authorization, tenant scoping, audit behavior, UI, and error handling are connected end-to-end where applicable.
- Unit tests cover business rules.
- Integration tests cover persistence, API behavior, authorization, and tenant boundaries where applicable.
- Import/attendance features prove provenance, conflict handling, retry safety, and no silent auto-merge.
- UI follows both design documents with light/dark modes, RTL/LTR, loading/empty/error states, keyboard/accessibility, and reduced motion.
- Relevant projects compile and relevant tests pass.
- Documentation and master plan are updated.
- No fake success, empty handler, hard-coded production data, or unreported TODO remains in the delivered path.

## 6. Build and verification loop

Run commands appropriate to the actual solution and installed workloads. At minimum, attempt:

- `dotnet restore <solution>`
- `dotnet build <solution> --no-restore`
- `dotnet test <solution> --no-build` after successful build, or build tests as needed
- `dotnet format <solution> --verify-no-changes` when supported by the repository

Build Blazor, API, worker, AppHost, and MAUI target frameworks separately if the aggregate solution build is blocked by platform-specific workloads. Do not claim a target was verified if its workload is absent. Aspire runtime validation may require Docker/SQL Server; state the exact missing prerequisite if unavailable.

Never apply migrations to a shared or production database. Creating migration source files is allowed; applying them to a real/shared DB requires explicit human approval. Never deploy, push, reset data, or run destructive database commands.

## 7. Completion report

When all achievable work is finished, report:

1. What was implemented by phase.
2. The three subagent reports and their ownership areas.
3. Projects and key files created/changed.
4. Commands executed and exact build/test results.
5. Security/tenant/audit evidence.
6. Features that are implemented vs partially implemented vs not implemented.
7. Platform, credential, or external-service blockers.
8. Unresolved business decisions recorded in `DECISIONS.md`.
9. The exact command to run the project locally.

Never say “complete” when major features remain placeholders or tests were not run. If a build gate remains blocked after focused repair rounds, explain the concrete blocker and stop only that blocked slice while preserving all verified progress.
