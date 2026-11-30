# PeopleFlow HR — Technical Architecture & Implementation Plan

> **Document:** Technical Implementation Specification  
> **Version:** 1.0  
> **Status:** Proposed technical baseline; package versions must be aligned and pinned when the solution is created  
> **Target framework baseline:** .NET 10 (subject to SDK and Aspire integration compatibility at implementation time)  
> **Last consolidated:** 30 November 2026

---

## 1. Technical Architecture Decision

### 1.1 Solution shape

PeopleFlow HR will be one repository and one Visual Studio solution, coordinated locally by **.NET Aspire**, with separate application projects:

- `PeopleFlow.AppHost` — Aspire orchestration entry point.
- `PeopleFlow.Api` — ASP.NET Core Web API; authoritative business/data boundary.
- `PeopleFlow.Web` — Blazor Web App for HR, managers, and company administrators.
- `PeopleFlow.Mobile` — .NET MAUI app for employees only.
- `PeopleFlow.Domain` — domain entities and business rules.
- `PeopleFlow.Application` — use cases, commands/queries, validators, interfaces.
- `PeopleFlow.Infrastructure` — EF Core, SQL Server, Identity storage, file storage, integrations.
- `PeopleFlow.Contracts` — API request/response contracts shared where appropriate; never share EF entities with clients.
- `PeopleFlow.Worker` — background processing for imports, parsing, reports, and outbox delivery.
- `PeopleFlow.ServiceDefaults` — Aspire defaults for server projects.
- `PeopleFlow.MauiServiceDefaults` — MAUI Aspire service discovery/telemetry defaults if the preview integration is adopted.
- `PeopleFlow.Tests.*` — unit, integration, and security tests.

Aspire is the application model/orchestrator; it does not merge MAUI, Blazor, and ASP.NET Core into one project. Each remains independently buildable and deployable where appropriate.

### 1.2 Important MAUI/Aspire compatibility note

Microsoft's current MAUI/Aspire documentation describes the MAUI integration as **Preview**, notes that some features are still being implemented, and says Visual Studio 2026 integration is not completely available. It lists .NET 10 SDK or later, Aspire 13 or later, a .NET 10+ MAUI app, and one or more web services as prerequisites.

Implementation rule:

- Keep MAUI able to run as a normal standalone app using environment-specific API configuration.
- Use `PeopleFlow.MauiServiceDefaults` and Aspire MAUI device resources when the compatible stable/preview packages work in the selected SDK/IDE.
- If AppHost MAUI orchestration is unstable, run API/Web/Worker/SQL through Aspire and launch the MAUI app separately. The mobile app still calls the same API over HTTPS.
- Do not let the core business logic depend on Aspire-specific APIs.
- Pin package versions centrally and avoid mixing arbitrary Aspire package versions.

Reference: [Microsoft — .NET MAUI integration with Aspire](https://learn.microsoft.com/dotnet/maui/data-cloud/aspire-integration).

### 1.3 Architecture style

Use **Modular Monolith + Clean Architecture**.

Do not start with microservices. The product has multiple modules but requires transactional workflows such as importing a batch, approving rows, committing employee records, and recording audit events. A modular monolith reduces operational complexity while preserving clear module boundaries.

---

## 2. High-Level Runtime Architecture

```mermaid
flowchart TD
    HR[HR / Manager / Admin Browser] --> WEB[PeopleFlow.Web - Blazor]
    EMP[Employee Mobile User] --> MAUI[PeopleFlow.Mobile - MAUI]
    WEB --> API[PeopleFlow.Api - ASP.NET Core Web API]
    MAUI --> API
    API --> APP[Application Use Cases]
    APP --> DOMAIN[Domain Rules]
    APP --> INFRA[Infrastructure Adapters]
    INFRA --> DB[(SQL Server)]
    INFRA --> FILES[(Private File Storage)]
    API --> OUTBOX[(Outbox / Job Queue)]
    WORKER[PeopleFlow.Worker] --> OUTBOX
    WORKER --> FILES
    WORKER --> DB
    APP --> AUDIT[Audit Writer]
    AUDIT --> DB
    AUDIT --> AUDITSTORE[(Protected Audit Archive)]
    APP --> NOTIFY[Notification Provider]
    APP --> EXT[Google / Attendance Device Adapters]
```

### 2.1 Responsibilities

**Blazor Web**
- Renders HR and management views.
- Handles form state and user interactions.
- Calls API application endpoints through typed client/services.
- Does not access SQL Server directly.
- Does not contain authoritative business validation.

**ASP.NET Core API**
- Authenticates and authorizes requests.
- Resolves tenant and employee context.
- Validates input and state transitions.
- Invokes application use cases.
- Coordinates database transaction and audit event creation.
- Exposes versioned endpoints and OpenAPI documentation.

**MAUI Mobile**
- Employee-only interface.
- Calls API via HTTPS.
- Stores only minimal non-sensitive cache needed for usability.
- Does not include HR admin routes or attendance punch capability.

**Worker**
- Parses large files.
- Performs data normalization and matching candidate generation.
- Generates exports and reports.
- Performs malware-scan integration and file-processing coordination.
- Dispatches notifications/outbox events.
- Does not independently approve employee data.

**AppHost**
- Defines local project resources and dependencies.
- Starts API, Web, Worker, SQL Server resource/container, and supported integrations.
- Supplies local connection/resource references.
- Exposes Aspire dashboard for development logs, traces, metrics, and health.

---

## 3. Solution and Project Structure

Recommended repository layout:

```text
PeopleFlow.HR/
│
├── PeopleFlow.HR.sln
├── Directory.Build.props
├── Directory.Packages.props
├── global.json
├── README.md
│
├── src/
│   ├── PeopleFlow.AppHost/
│   │   ├── AppHost.cs
│   │   └── PeopleFlow.AppHost.csproj
│   │
│   ├── PeopleFlow.ServiceDefaults/
│   │   ├── Extensions.cs
│   │   └── PeopleFlow.ServiceDefaults.csproj
│   │
│   ├── PeopleFlow.MauiServiceDefaults/
│   │   └── Extensions.cs
│   │
│   ├── PeopleFlow.Domain/
│   │   ├── Common/
│   │   ├── Companies/
│   │   ├── CoreHR/
│   │   ├── Onboarding/
│   │   ├── DataImport/
│   │   ├── Attendance/
│   │   ├── LeaveManagement/
│   │   ├── Performance/
│   │   └── Auditing/
│   │
│   ├── PeopleFlow.Application/
│   │   ├── Abstractions/
│   │   ├── Common/
│   │   ├── Companies/
│   │   ├── CoreHR/
│   │   ├── Onboarding/
│   │   ├── DataImport/
│   │   ├── Attendance/
│   │   ├── LeaveManagement/
│   │   ├── EmployeeSelfService/
│   │   ├── Performance/
│   │   ├── Reports/
│   │   └── Auditing/
│   │
│   ├── PeopleFlow.Contracts/
│   │   ├── Common/
│   │   ├── Employees/
│   │   ├── Imports/
│   │   ├── Attendance/
│   │   ├── Leaves/
│   │   └── Audit/
│   │
│   ├── PeopleFlow.Infrastructure/
│   │   ├── Persistence/
│   │   ├── Identity/
│   │   ├── FileStorage/
│   │   ├── FileProcessing/
│   │   ├── ImportAdapters/
│   │   ├── AttendanceAdapters/
│   │   ├── Notifications/
│   │   ├── AuditArchive/
│   │   └── Security/
│   │
│   ├── PeopleFlow.Api/
│   │   ├── Endpoints/
│   │   ├── Middleware/
│   │   ├── Authentication/
│   │   ├── OpenApi/
│   │   └── Program.cs
│   │
│   ├── PeopleFlow.Web/
│   │   ├── Components/
│   │   ├── Layout/
│   │   ├── Pages/
│   │   ├── Features/
│   │   ├── Services/
│   │   └── Program.cs
│   │
│   ├── PeopleFlow.Mobile/
│   │   ├── Views/
│   │   ├── ViewModels/
│   │   ├── Services/
│   │   ├── Navigation/
│   │   ├── Resources/
│   │   └── MauiProgram.cs
│   │
│   └── PeopleFlow.Worker/
│       ├── Jobs/
│       ├── Consumers/
│       └── Program.cs
│
└── tests/
    ├── PeopleFlow.Domain.Tests/
    ├── PeopleFlow.Application.Tests/
    ├── PeopleFlow.Infrastructure.Tests/
    ├── PeopleFlow.Api.IntegrationTests/
    └── PeopleFlow.Security.Tests/
```

### 3.1 Dependency rules

- `Domain` references no Infrastructure, API, Blazor, MAUI, or EF Core implementation.
- `Application` references Domain and abstractions only.
- `Infrastructure` implements Application abstractions and references Domain/Application.
- `Api` composes Application and Infrastructure through dependency injection.
- `Web` and `Mobile` call API contracts; they do not reference Infrastructure or database entities.
- `Worker` uses Application use cases and Infrastructure adapters.
- `AppHost` references projects only to orchestrate them; business rules do not live there.
- `ServiceDefaults` contains only Aspire service setup (telemetry, health, discovery, resilience), not domain models or business services.

---

## 4. Aspire AppHost Plan

### 4.1 Resources to orchestrate

Development AppHost should register:

- SQL Server (container or developer-managed instance; use persistent volume for local container data).
- `PeopleFlow.Api`.
- `PeopleFlow.Web`.
- `PeopleFlow.Worker`.
- Optional Redis only if required by a measured background queue/cache need; do not add it just for architecture decoration.
- Optional malware scanning service or local scanner integration.
- MAUI app/device resources if the installed Aspire MAUI integration is compatible.

### 4.2 Conceptual AppHost code

The exact APIs and package names must be checked against the selected Aspire release. Conceptual layout:

```csharp
var builder = DistributedApplication.CreateBuilder(args);

var sql = builder.AddSqlServer("sql")
    .WithDataVolume("peopleflow-sql-data");

var db = sql.AddDatabase("peopleflowdb");

var api = builder.AddProject<Projects.PeopleFlow_Api>("api")
    .WithReference(db)
    .WaitFor(db);

builder.AddProject<Projects.PeopleFlow_Worker>("worker")
    .WithReference(db)
    .WaitFor(db)
    .WithReference(api);

builder.AddProject<Projects.PeopleFlow_Web>("web")
    .WithReference(api)
    .WaitFor(api)
    .WithExternalHttpEndpoints();

// MAUI registration is conditional on a compatible Aspire.Hosting.Maui package.
// Keep the MAUI app runnable separately if this integration is unavailable.

builder.Build().Run();
```

This is an architecture sketch, not a guaranteed compile-ready file. Aspire APIs, resource extensions, SQL Server integration methods, and generated project identifiers can change between package versions. Validate the implementation against the installed stable Aspire packages.

### 4.3 Service Defaults

Use the server ServiceDefaults project to configure:

- OpenTelemetry logs, metrics, and distributed tracing.
- Health checks.
- Service discovery.
- Resilient HttpClient configuration.

Use MAUI service defaults only according to the MAUI Aspire integration guide. Do not copy ASP.NET Core service defaults blindly into the MAUI project.

### 4.4 Development versus production

AppHost is primarily the developer-facing application model and orchestration tool. Production deployment still needs deliberate choices for API/Web hosting, database hosting, private file storage, secrets, logging, backups, and network exposure. Do not expose the Aspire dashboard as a public production admin portal.

---

## 5. Authentication and Authorization Design

### 5.1 Identity model

Use ASP.NET Core Identity for user accounts, password policies, lockout, role membership, and account lifecycle. Add company membership and application permissions.

For clients:

- Blazor Web should use secure server-managed authentication (for example, an HTTP-only, Secure, SameSite cookie and a BFF-style server call to the API where appropriate).
- MAUI should use a standards-based OpenID Connect/OAuth authorization flow with Authorization Code + PKCE through a selected identity provider.
- Do not implement custom cryptographic token generation.
- Access tokens must be short-lived; refresh-token handling must be protected and revocable.

The concrete OIDC server/provider (self-hosted OpenIddict, organizational identity provider, or other approved provider) is an implementation decision to settle before production authentication work.

### 5.2 Claims and tenant context

A signed identity may include user ID and relevant membership references. The server must verify active membership and permissions for the current company on every request. Avoid trusting arbitrary tenant IDs from route/body/query parameters.

### 5.3 Permission examples

```text
Employees.View
Employees.Create
Employees.Update
Employees.Archive
Employees.Export
Imports.Create
Imports.Process
Imports.ResolveIdentity
Imports.SelectFieldSource
Imports.Commit
Attendance.Import
Attendance.Review
Attendance.Adjust
Attendance.Finalize
Leaves.ViewOwn
Leaves.RequestOwn
Leaves.Manage
Leaves.Approve
Performance.Manage
Audit.View
Audit.Review
Audit.Flag
Audit.ViewSensitive
Users.Manage
Roles.Manage
CompanySettings.Manage
```

Permissions are combined with resource scope (own employee, department, company, platform).

### 5.4 Employee-only mobile enforcement

The API must derive the employee record linked to the authenticated user. Do not accept an arbitrary `employeeId` from the mobile app for self-service endpoints. For a route that includes an employee ID, verify it matches the authenticated employee or that an explicit permission grants broader access.

---

## 6. Domain and Application Design

### 6.1 Domain module boundaries

- Companies: Company, Branch, Department, JobPosition, CompanySettings.
- Core HR: Employee, Contact, Contract, Document, EmployeeHistory.
- Onboarding: OnboardingDraft, OnboardingBatch, OnboardingStatus.
- Data Import: ImportBatch, ImportFile, ImportRow, FieldMapping, FieldCandidate, ImportIssue, ImportDecision.
- Attendance: AttendanceSource, AttendanceRawEvent, DailyAttendance, Adjustment, Shift, Schedule, Policy, Period.
- Leave: LeaveType, LeavePolicy, BalanceAccount, BalanceTransaction, LeaveRequest, ApprovalStep.
- Performance: Cycle, Goal, ReviewTemplate, Review, Score, DevelopmentPlan.
- Audit: AuditEvent, AuditEventDetail, AuditReviewAction, SecurityEvent, DataExport.

### 6.2 Use-case-first application layer

Prefer use cases that express business actions rather than exposing generic repository CRUD everywhere.

Examples:

- `CreateEmployeeDraftFromImport`
- `FindPossibleEmployeeMatches`
- `ResolveEmployeeIdentity`
- `SelectEmployeeFieldSource`
- `ApproveOnboardingBatch`
- `CommitEmployeeImportRows`
- `ImportAttendanceFile`
- `CalculateDailyAttendance`
- `CreateAttendanceAdjustment`
- `FinalizeAttendancePeriod`
- `SubmitLeaveRequest`
- `ApproveLeaveRequest`
- `CreateAuditReviewAction`
- `ExportEmployeeData`

A use case owns authorization checks, validation, transaction boundaries, and audit creation.

### 6.3 Validation layers

- Transport validation: required fields, lengths, formats, file limits.
- Application validation: permission, tenant, entity existence, valid state transition.
- Domain validation: business invariants such as date ranges and legal status transitions.
- Database constraints: unique keys, foreign keys, concurrency, and tenant consistency.

No single validation layer replaces the others.

---

## 7. Database Design — Proposed Entity Fields

The following fields are a starting schema. Final column types, nullability, indexes, encryption strategy, and normalization must be confirmed in the ERD.

### 7.1 Common conventions

For tenant-owned entities, use a consistent tenant key such as `CompanyId` (or a deliberate `TenantId` abstraction). Not every lookup/global platform entity needs it, but every company-owned record must have an unambiguous ownership path.

Common fields where appropriate:

- `Id` (GUID or long; choose one strategy and apply consistently).
- `CompanyId`.
- `CreatedAtUtc`, `CreatedByUserId`.
- `UpdatedAtUtc`, `UpdatedByUserId` for operational convenience (audit history remains authoritative).
- `RowVersion` for concurrency where needed.
- `IsArchived` / `ArchivedAtUtc` only where soft archive is appropriate.

Do not rely on `UpdatedByUserId` columns as a replacement for AuditEvents.

### 7.2 Core HR tables

**Company**
- Id, Name, LegalName, RegistrationNumber (restricted), CountryCode, TimeZoneId, DefaultCulture, ContactEmail, ContactPhone, Status.

**Branch**
- Id, CompanyId, Code, Name, Address, TimeZoneId, IsActive.

**Department**
- Id, CompanyId, ParentDepartmentId, Code, Name, ManagerEmployeeId, IsActive.

**JobPosition**
- Id, CompanyId, Code, Title, Description, DepartmentId (optional), IsActive.

**Employee**
- Id, CompanyId, EmployeeCode, FirstName, MiddleName, LastName, DisplayName, DateOfBirth, Gender (if needed), IdentityNumberEncrypted or protected reference, IdentityLookupHash (keyed hash for exact matching if required), Email, Phone, Address, HireDate, EmploymentType, EmploymentStatus, BranchId, DepartmentId, JobPositionId, DirectManagerEmployeeId, WorkScheduleId, LeavePolicyId, OnboardingCompletedAtUtc.

Important: employee code should be unique per company, not globally. Sensitive identity data must not be placed in ordinary search indexes or audit payloads.

**EmployeeContact**
- Id, CompanyId, EmployeeId, ContactType, ValueProtected, IsPrimary, VerifiedAtUtc (only if actual verification occurred).

**EmploymentContract**
- Id, CompanyId, EmployeeId, ContractNumber, ContractType, StartDate, EndDate, Status, FileId, Notes.

**EmployeeDocument**
- Id, CompanyId, EmployeeId, DocumentType, FileId, OriginalFileName, UploadedAtUtc, UploadedByUserId, ValidFrom, ValidTo, VerificationStatus, VerifiedByUserId, VerifiedAtUtc.

**EmployeeHistory**
- Id, CompanyId, EmployeeId, ChangeType, EffectiveFrom, EffectiveTo, PreviousReference, NewReference, Reason, AuditEventId.

**EmployeeOnboardingDraft**
- Id, CompanyId, ImportBatchId (nullable for manual), DraftReference, ProposedEmployeeCode, Status, CreatedByUserId, ReviewedByUserId, ApprovedAtUtc, LinkedEmployeeId (nullable).

### 7.3 Import tables

**ImportBatch**
- Id, CompanyId, Purpose, Status, CreatedByUserId, CreatedAtUtc, ProcessingStartedAtUtc, ProcessingFinishedAtUtc, ApprovedByUserId, ApprovedAtUtc, SummaryJson (non-sensitive summary), CorrelationId.

**ImportFile**
- Id, CompanyId, ImportBatchId, OriginalFileName, StorageKey, DetectedMediaType, SizeBytes, Sha256, ScanStatus, ParseStatus, UploadedByUserId, UploadedAtUtc, RetentionUntilUtc.

**ImportRow**
- Id, CompanyId, ImportFileId, SourceSheet, SourceRowNumber, SourcePageNumber, RawPayloadProtected, NormalizedPayload, RowStatus, LinkedDraftId, ErrorCount.

**ImportFieldMapping**
- Id, CompanyId, ImportBatchId or MappingTemplateId, SourceColumnName, TargetFieldName, TransformationKey, IsRequired.

**ImportFieldCandidate**
- Id, CompanyId, ImportRowId, TargetEntityDraftId, TargetFieldName, OriginalValueProtected, NormalizedValue, SourceReference, ExtractionMethod, ConfidenceScore, IsSelected, SelectedByUserId, SelectedAtUtc.

**ImportIssue**
- Id, CompanyId, ImportRowId, IssueType, Severity, FieldName, MessageCode, DetailsProtected, ResolutionStatus, ResolvedByUserId, ResolvedAtUtc.

**ImportDecision**
- Id, CompanyId, ImportRowId, DecisionType (new/existing/hold/not-duplicate/reject), MatchedEmployeeId, Reason, DecidedByUserId, DecidedAtUtc.

**ImportMappingTemplate**
- Id, CompanyId, Name, SourceFormat, MappingJson, CreatedByUserId, UpdatedAtUtc.

### 7.4 Attendance tables

**AttendanceSource**
- Id, CompanyId, Name, SourceType, Vendor, DeviceIdentifier, MappingTemplateId, IsActive.

**AttendanceImportBatch**
- Id, CompanyId, ImportBatchId, AttendanceSourceId, PeriodStart, PeriodEnd, Status, ImportedByUserId, FinalizedByUserId, FinalizedAtUtc.

**AttendanceRawEvent**
- Id, CompanyId, AttendanceImportBatchId, SourceEventId, EmployeeCodeFromSource, EmployeeId (nullable until matched), EventTimestampUtc, EventDirection, DeviceIdentifier, SourceRowReference, RawPayloadProtected, DuplicateGroupKey, IsMatched, IsDuplicate.

**AttendanceDailyRecord**
- Id, CompanyId, EmployeeId, WorkDate, ScheduledStartUtc, ScheduledEndUtc, FirstInUtc, LastOutUtc, WorkedMinutes, LateMinutes, EarlyLeaveMinutes, MissingPunchStatus, AbsenceStatus, OvertimeCandidateMinutes, ReviewStatus, FinalizedPeriodId, CalculationVersion.

**AttendanceAdjustment**
- Id, CompanyId, AttendanceDailyRecordId, RawEventId (nullable), FieldName, OldValue, NewValue, Reason, CreatedByUserId, CreatedAtUtc, ReversesAdjustmentId (nullable).

**WorkShift / WorkSchedule / EmployeeSchedule / AttendancePolicy / Holiday / AttendancePeriod**
- Define start/end, break rules, timezone, effective dates, grace periods, rounding, workdays, policy assignments, period status, and finalization history.

### 7.5 Leave tables

**LeaveType**
- Id, CompanyId, Code, Name, IsPaid, RequiresAttachment, IsActive.

**LeavePolicy**
- Id, CompanyId, Name, AccrualMethod, AnnualAllowance, CarryOverRule, MaxConsecutiveDays, EffectiveFrom, EffectiveTo, PolicyRulesJson.

**EmployeeLeavePolicy**
- Id, CompanyId, EmployeeId, LeavePolicyId, EffectiveFrom, EffectiveTo.

**LeaveBalanceAccount**
- Id, CompanyId, EmployeeId, LeaveTypeId, CurrentBalanceProjection, LastCalculatedAtUtc.

**LeaveBalanceTransaction**
- Id, CompanyId, EmployeeId, LeaveTypeId, TransactionType, Amount, EffectiveDate, RelatedLeaveRequestId, Reason, CreatedByUserId, AuditEventId.

**LeaveRequest**
- Id, CompanyId, EmployeeId, LeaveTypeId, StartDate, EndDate, RequestedUnits, Reason, AttachmentFileId, Status, SubmittedAtUtc, CancelledAtUtc.

**LeaveApprovalStep / LeaveApprovalAction**
- Configure approver role/user/manager rule, sequence, decision, actor, timestamp, and comments.

### 7.6 Performance tables

`PerformanceCycle`, `ReviewTemplate`, `ReviewCriterion`, `PerformanceGoal`, `GoalProgress`, `PerformanceReview`, `ReviewScore`, `DevelopmentPlan` with CompanyId, employee/manager references, cycle dates, status, target/actual values, scoring rules, comments, and audit references as appropriate.

### 7.7 Audit/security tables

**AuditEvent**
- Id, CompanyId, ActorUserId, ActorRoleSnapshot, ActionType, EntityType, EntityId, OccurredAtUtc, Reason, Outcome, CorrelationId, SourceReference, PreviousHash, EventHash, ArchiveStatus.

**AuditEventDetail**
- Id, AuditEventId, FieldName, OldValueProtectedOrRedacted, NewValueProtectedOrRedacted, SensitivityLevel.

**AuditReviewAction**
- Id, CompanyId, AuditEventId, ReviewerUserId, ActionType (review/flag/request-correction/resolve), Comment, CreatedAtUtc, RelatedCorrectionAuditEventId.

**DataExport / DataExportDownload**
- Requester, company scope, data type, filters, selected columns, record count, file hash, storage key, generated/downloaded timestamps, purpose, recipient where applicable.

**SecurityEvent / SensitiveDataAccessEvent / OutboxMessage**
- Store security event type, actor, target, outcome, correlation information, and durable delivery state. Keep sensitive payloads minimized.

---

## 8. Multi-Tenancy and Database Integrity

### 8.1 Initial strategy

Use a shared SQL Server database with `CompanyId` on tenant-owned data. This is appropriate for the portfolio MVP and can serve multiple companies when tenant isolation is implemented rigorously.

### 8.2 Isolation requirements

- Derive active company membership from authenticated identity.
- Scope every query and command to company context.
- Use EF Core global filters as defense-in-depth, not as the only security control.
- Add composite unique indexes such as `(CompanyId, EmployeeCode)`.
- Where practical, use composite foreign keys that include CompanyId to prevent cross-company relationships.
- Test direct-object-reference attacks by changing IDs in requests.
- Ensure background jobs carry an explicit tenant context and cannot process one tenant's data as another tenant.

### 8.3 Data ownership

Platform-level users and global lookup data may not require CompanyId. Company-owned business records do. Document the distinction for each entity rather than adding CompanyId mechanically to every table.

---

## 9. API Design

Use versioned REST endpoints under `/api/v1`. Use DTOs, pagination, filtering, stable error codes, and consistent authorization policies. The list below is a proposed endpoint inventory, not a requirement to implement every endpoint in the MVP.

### 9.1 Authentication and profile

```text
GET    /api/v1/me
GET    /api/v1/me/employee-profile
GET    /api/v1/me/notifications
POST   /api/v1/me/data-correction-requests
```

Authentication routes depend on the selected OIDC/Identity configuration.

### 9.2 Companies and organization

```text
GET/POST         /api/v1/companies (platform scope only)
GET/PUT          /api/v1/company
GET/POST         /api/v1/branches
PUT/DELETE       /api/v1/branches/{id} (archive semantics)
GET/POST         /api/v1/departments
PUT/DELETE       /api/v1/departments/{id}
GET/POST         /api/v1/job-positions
PUT/DELETE       /api/v1/job-positions/{id}
```

### 9.3 Employees

```text
GET    /api/v1/employees?search=&departmentId=&status=&page=&pageSize=
POST   /api/v1/employees
GET    /api/v1/employees/{id}
PUT    /api/v1/employees/{id}
POST   /api/v1/employees/{id}/archive
GET    /api/v1/employees/{id}/history
GET    /api/v1/employees/{id}/documents
POST   /api/v1/employees/{id}/documents
GET    /api/v1/employees/{id}/audit-history
```

Avoid generic hard-delete endpoints for employees.

### 9.4 Onboarding and import

```text
POST   /api/v1/import-batches
POST   /api/v1/import-batches/{batchId}/files
POST   /api/v1/import-batches/{batchId}/process
GET    /api/v1/import-batches/{batchId}
GET    /api/v1/import-batches/{batchId}/rows
GET    /api/v1/import-batches/{batchId}/issues
POST   /api/v1/import-batches/{batchId}/field-mappings
POST   /api/v1/import-batches/{batchId}/identity-decisions
POST   /api/v1/import-batches/{batchId}/field-selections
POST   /api/v1/import-batches/{batchId}/approve
POST   /api/v1/import-batches/{batchId}/commit
POST   /api/v1/import-batches/{batchId}/cancel
GET    /api/v1/import-mapping-templates
POST   /api/v1/import-mapping-templates
```

The upload endpoint should return a batch/file reference and processing status, not parse a large file synchronously in the HTTP request.

### 9.5 Attendance

```text
POST   /api/v1/attendance/import-batches
POST   /api/v1/attendance/import-batches/{id}/files
POST   /api/v1/attendance/import-batches/{id}/process
GET    /api/v1/attendance/import-batches/{id}
GET    /api/v1/attendance/daily-records
GET    /api/v1/attendance/exceptions
POST   /api/v1/attendance/adjustments
POST   /api/v1/attendance/periods/{id}/finalize
POST   /api/v1/attendance/periods/{id}/reopen
GET    /api/v1/attendance/reports/monthly
```

### 9.6 Leave

```text
GET    /api/v1/me/leave-balances
GET    /api/v1/me/leave-requests
POST   /api/v1/me/leave-requests
GET    /api/v1/me/leave-requests/{id}
POST   /api/v1/leave-requests/{id}/withdraw
GET    /api/v1/leave-requests (authorized HR/approver scope)
POST   /api/v1/leave-requests/{id}/approve
POST   /api/v1/leave-requests/{id}/reject
GET/POST /api/v1/leave-types
GET/POST /api/v1/leave-policies
```

### 9.7 Performance

```text
GET/POST /api/v1/performance/cycles
GET/PUT  /api/v1/performance/cycles/{id}
GET/POST /api/v1/performance/goals
GET/POST /api/v1/performance/reviews
POST     /api/v1/performance/reviews/{id}/submit
POST     /api/v1/performance/reviews/{id}/finalize
```

### 9.8 Audit and exports

```text
GET    /api/v1/audit/events
GET    /api/v1/audit/events/{id}
POST   /api/v1/audit/events/{id}/review-actions
GET    /api/v1/audit/security-events
POST   /api/v1/exports
GET    /api/v1/exports/{id}
GET    /api/v1/exports/{id}/download
```

The API must never expose audit mutation endpoints such as `PUT /audit/events/{id}` or `DELETE /audit/events/{id}` to ordinary product roles.

---

## 10. View / Page Inventory

The following is the estimated page count for the first complete product design. A page is a route-level screen; dialogs, drawers, tabs, and reusable components are not counted as separate pages. Some pages are delivered in later releases.

### 10.1 Blazor Web — 57 planned route-level pages

| Area | Pages | Count |
|---|---|---:|
| Authentication | Login, Forgot Password, Access Denied | 3 |
| Dashboard | Main Dashboard | 1 |
| Core HR | Employee List, Create Employee, Employee Details, Edit Employee, Employee History, Employee Documents, Departments, Branches, Job Positions, Organization Structure, Contracts | 11 |
| Onboarding | Onboarding Batches, New Onboarding, Batch Details, Batch Review | 4 |
| Smart Import | Import List, New Import, Import Details, Field Mapping, Data Review, Mapping Templates | 6 |
| Attendance | Attendance Dashboard, Import Attendance, Import Batch Details, Attendance Review, Shifts, Schedules, Attendance Reports | 7 |
| Leave | Leave Requests, Request Details, Leave Types, Leave Policies, Leave Balances | 5 |
| Performance | Review Cycles, Cycle Details, Goals, Reviews, Review Details | 5 |
| Reports | Reports Home, Employee Reports, Attendance Reports, Leave Reports | 4 |
| Audit & Monitoring | Activity History, Event Details, Import/Export History, Security Events, Manager Review Queue | 5 |
| Settings | Company Settings, Users, Roles, Permissions, Notification Settings, Retention Settings | 6 |
| **Total** |  | **57** |

### 10.2 MAUI Mobile — 11 planned employee pages

| # | Page | Main purpose |
|---:|---|---|
| 1 | Login | Employee authentication |
| 2 | Home | Personal summary and pending items |
| 3 | My Profile | Own personal profile |
| 4 | Employment Details | Own department, position, branch, manager, and dates |
| 5 | My Documents | Permitted personal documents |
| 6 | My Attendance | Own reviewed/finalized attendance history; no punch action |
| 7 | My Leave Balance | Leave balances |
| 8 | New Leave Request | Submit leave request |
| 9 | Leave Request Details | Request status and history |
| 10 | Notifications | Personal notifications |
| 11 | Settings | Language, preferences, sign out |

**Estimated total:** 68 route-level screens across Web and Mobile (57 Web + 11 Mobile). This is a planning count, not a commitment to create 68 separate code-behind files. Reuse components, layouts, tabs, and dialogs.

### 10.3 MVP-first screen subset

Do not build all 68 at once. MVP should prioritize:

- Web: Login, Dashboard, Employees, Employee Details, Create/Edit Employee, Onboarding Batches, New Import, Import Details, Field Mapping, Data Review, Attendance Dashboard, Attendance Import, Attendance Review, Audit Activity, Audit Event Details, Users/Roles/Company Settings.
- Mobile can begin after the employee/leave API is stable; initial mobile delivery may contain Login, Home, Profile, Leave Balance, New Leave Request, Leave Request Details, Notifications.

---

## 11. UI Data Entry and Interaction Rules

### 11.1 Forms

- Use explicit DTOs and validation models.
- Separate create/edit forms from read-only profile pages.
- Group employee form fields into Personal, Contact, Employment, and Documents sections.
- Show required/optional status.
- Validate in the UI for fast feedback and repeat validation in the API.
- Preserve user input when a non-destructive validation error occurs.
- Never display a successful save before the API confirms success.

### 11.2 Bulk import review

- Display batch summary: files, rows, valid, conflict, duplicate candidates, missing data, rejected.
- Provide filters for issue type and source file.
- Provide row-level review and field-level source selection.
- Support bulk approval only for rows that satisfy required checks.
- Keep unresolved rows out of official Employee records.
- Show a preview of changes before updating existing employees.
- Use idempotent commit operations.

### 11.3 Employee matching UI

- Show match signals rather than only a single opaque score.
- Mask sensitive identifiers.
- Provide `Existing Employee`, `New Employee`, `Not a Duplicate`, and `Needs Investigation` decisions.
- Require a reason for overriding a strong identifier conflict or rejecting a likely match.
- Record the user's decision and timestamp.

### 11.4 Concurrency

Use optimistic concurrency (for example, SQL Server rowversion) for employee edits and batch review. If a record changed since HR opened it, show the current values and require the user to reconcile rather than silently overwrite another user's work.

---

## 12. File Processing and Background Jobs

### 12.1 File adapters

Define interfaces such as:

```csharp
public interface IImportFileParser
{
    bool CanParse(string detectedMediaType, string extension);
    Task<ParsedFileResult> ParseAsync(
        Stream file,
        ImportParsingOptions options,
        CancellationToken cancellationToken);
}
```

Implement adapters for Excel, CSV, PDF/Word extraction, and attendance vendor formats. Do not make domain logic depend on a specific Excel/PDF library.

### 12.2 Background job states

`Queued -> Running -> Succeeded / PartiallySucceeded / Failed / Cancelled`.

A job should contain tenant ID, actor ID, correlation ID, batch ID, retry count, and safe processing metadata. Do not put raw sensitive employee data into a general queue message; use secure storage references.

### 12.3 Processing safety

- File signature checks, limits, archive expansion limits, malware scan, isolated parsing, timeout, cancellation.
- No macros/scripts.
- Validate sheet/row counts and protect against formula injection in exported CSV/Excel.
- Escape untrusted text in Blazor views.
- Use parameterized database access through EF Core.
- Treat extracted CV text as untrusted user content.

### 12.4 Source provenance

Every selected field candidate should retain a source reference:

`ImportFileId + SheetName + RowNumber` for spreadsheets, or `ImportFileId + Page/Section` for documents when available.

---

## 13. Audit Implementation Pattern

### 13.1 Explicit audit writer

Use a dedicated application abstraction, for example:

```csharp
public interface IAuditWriter
{
    Task WriteAsync(AuditEventDraft draft, CancellationToken cancellationToken);
}
```

Do not rely exclusively on a generic EF Core SaveChanges interceptor to infer the meaning of every business action. The use case knows whether an operation was an employee approval, attendance correction, import commit, archive, or export and should provide that context explicitly.

### 13.2 Transactional consistency

For a database mutation:

1. Begin transaction.
2. Apply the business change.
3. Add audit event and details.
4. Add outbox message for protected archive/notification if needed.
5. Save and commit.

If the audit insert fails, the business mutation should not silently commit without the required audit record.

### 13.3 Before/after payload

- Store changed field names.
- Store only permitted before/after values.
- Mask or encrypt highly sensitive values.
- Keep large documents in private storage and record a file reference/hash rather than copying file bytes into audit rows.
- Record reason and source/ImportBatch references.

### 13.4 Manager reviews

`AuditReviewAction` is a separate append-only history linked to the original event. Manager comments do not mutate the original AuditEvent. A correction is a new business operation and creates a new AuditEvent.

### 13.5 Export audit

Generate exports through a controlled service. Record selected columns, filters, authorized scope, output hash, and generated file reference. Downloads should be short-lived and authorization checked again when fetched.

---

## 14. Application Security Checklist

- [ ] HTTPS everywhere outside local development.
- [ ] Individual accounts; no shared HR credentials.
- [ ] MFA for privileged roles where possible.
- [ ] API authorization on every operation.
- [ ] Tenant scope derived server-side.
- [ ] Employee self-service endpoints derive employee ID from identity.
- [ ] File quarantine and malware scan.
- [ ] Limits on file size, row count, archive expansion, and parser runtime.
- [ ] Secrets stored outside source control.
- [ ] Sensitive database fields protected at rest.
- [ ] Sensitive values masked in logs and UI.
- [ ] Audit storage isolated and protected.
- [ ] Backup and restore tests.
- [ ] Rate limiting and login protection.
- [ ] CSRF protection for cookie-authenticated web workflows.
- [ ] Secure CORS policy; do not allow arbitrary origins.
- [ ] Output encoding and safe file export to prevent formula injection.
- [ ] Dependency scanning and timely package updates.
- [ ] Security tests for IDOR and cross-tenant data access.

---

## 15. Testing Strategy

### 15.1 Domain unit tests

Test:
- Employee state transitions.
- Leave balance ledger arithmetic.
- Attendance calculations (late, breaks, midnight shifts, holidays, leave, missing punches).
- Import row state transitions.
- Duplicate matching rules as signals, not automatic identity decisions.
- Permission/scope policy helpers.

### 15.2 Application tests

Test:
- HR source selection and approval.
- Batch commit with partial failures.
- Idempotent import retry.
- Attendance adjustment with raw event preservation.
- Leave approval and balance transaction creation.
- Audit creation on every important mutation.
- Manager review/flag/correction request.

### 15.3 Integration tests

Test with a real relational database engine or a containerized SQL Server-compatible test environment; EF Core InMemory is not a substitute for relational behavior, constraints, transactions, or concurrency tests.

### 15.4 Security tests

Test:
- Company A cannot read Company B records.
- Employee A cannot read Employee B profile/leave/attendance.
- HR without export permission cannot export sensitive fields.
- Department Manager cannot access another department.
- HR cannot modify audit events.
- Tampered upload is rejected.
- Replayed/retried import does not duplicate records.

### 15.5 UI tests

Test critical forms, bulk review workflow, mobile leave request flow, loading/error states, RTL layout, and keyboard/accessibility behavior.

---

## 16. Implementation Phases and Deliverables

| Phase | Deliverables | Exit condition |
|---|---|---|
| 0. Analysis | SRS, business rules, ERD, screen map | Product scope approved |
| 1. Aspire foundation | AppHost, API, Web, Worker, SQL, telemetry | Projects run together locally |
| 2. Security foundation | Identity, tenant context, permissions, audit writer | Tenant/security tests pass |
| 3. Core HR | Company structure and employee CRUD | Single employee workflow complete |
| 4. Smart Import | Excel/CSV, mapping, matching, source selection, commit | 100-record test batch works without silent merge |
| 5. Attendance | Import, raw events, calculations, adjustments, finalize | Defined attendance file processed and audited |
| 6. Manager oversight | Activity timeline, filters, before/after, review actions | Manager can review HR activity |
| 7. Leave + ESS | Policies, requests, approvals, MAUI employee app | Employee can request leave and track status |
| 8. Performance | Cycles, goals, reviews | End-to-end cycle works |
| 9. Advanced | CV parsing, Google API, device adapters, reports | Each integration independently tested |

---

## 17. Build and Run Conventions

- Use a pinned .NET SDK via `global.json` after selecting the installed SDK.
- Use `Directory.Packages.props` for central package version management.
- Align all Aspire packages to a compatible release train.
- Keep secrets in user secrets for local development and a proper secret manager in production.
- Use EF Core migrations from a designated startup project/tooling setup.
- Do not let multiple projects independently create or migrate the same database at runtime without a controlled migration strategy.
- Create a local developer seed for a demo tenant, HR user, manager user, and employee users. Never seed production with known passwords.
- Use separate Development, Test, Staging, and Production configurations.

Possible solution creation order:

1. Create solution and `PeopleFlow.AppHost`.
2. Create Domain and Application class libraries.
3. Create Infrastructure and Contracts.
4. Create API and add ServiceDefaults.
5. Create Blazor Web App.
6. Create MAUI app and MAUI service defaults (if supported by selected Aspire tooling).
7. Create Worker.
8. Add projects/resources to AppHost.
9. Add tests.
10. Confirm `dotnet build` and local orchestration before implementing business features.

Do not copy template commands blindly across SDK releases. Check installed templates with `dotnet new list` and use the current Microsoft/Aspire templates.

---

## 18. Technical Risks and Mitigations

| Risk | Mitigation |
|---|---|
| MAUI/Aspire integration preview instability | Keep MAUI runnable independently; AppHost integration is optional for local development |
| Complex multi-tenant authorization | Central tenant context, scoped application services, composite constraints, security tests |
| Duplicate employee identity matching | Human decision; explain match signals; never auto-merge |
| Low-quality source files | Quarantine, mapping, validation, source references, rejection reports |
| CV extraction errors | Confidence labels and field-level HR confirmation |
| Attendance vendor differences | Adapter pattern and versioned import mappings |
| Audit tampering by privileged infrastructure user | Independent protected archive, signatures, restricted admin access, backups |
| Large import timeouts | Background worker, batch state, retry and idempotency |
| Overly broad MVP | Implement one vertical workflow at a time |

---

## 19. Official References

- [Aspire AppHost overview](https://learn.microsoft.com/dotnet/aspire/fundamentals/app-host-overview)
- [Aspire Service Defaults](https://learn.microsoft.com/dotnet/aspire/fundamentals/service-defaults)
- [Build your first Aspire app](https://learn.microsoft.com/dotnet/aspire/get-started/build-your-first-aspire-app)
- [.NET MAUI integration with Aspire](https://learn.microsoft.com/dotnet/maui/data-cloud/aspire-integration) — currently marked Preview in the documentation; verify current package and IDE compatibility.
- [Aspire deployment overview](https://learn.microsoft.com/dotnet/aspire/deployment/overview)
- [ASP.NET Core documentation](https://learn.microsoft.com/aspnet/core/)
- [Blazor documentation](https://learn.microsoft.com/aspnet/core/blazor/)
- [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/)
- [EF Core documentation](https://learn.microsoft.com/ef/core/)
