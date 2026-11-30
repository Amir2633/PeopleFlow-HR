# PeopleFlow HR — Product Definition & Functional Specification

> **Document:** Product Definition  
> **Version:** 1.0  
> **Status:** Baseline agreed during product discussion; detailed policies remain configurable/TBD where marked  
> **Product name:** PeopleFlow HR (working name)  
> **Primary language:** Arabic, with English support  
> **Last consolidated:** 30 November 2026

---

## 1. Product Overview

### 1.1 Product vision

PeopleFlow HR is a multi-company Human Resource Management Platform designed to help organizations manage employee information and HR operations while reducing repetitive manual data entry.

The product is centered on three ideas:

1. **Smart data operations:** collect information from spreadsheets, forms, CVs, attendance exports, and other approved sources; extract and organize it; identify missing, inconsistent, or potentially duplicate records; and prepare it for HR review.
2. **Human-controlled official data:** the system may suggest matches and validate formats, but an authorized HR user chooses the source of each official field and approves the creation or update of employee records.
3. **Accountability and traceability:** important actions are recorded with the actor, time, affected record, source, reason, and before/after values where appropriate. Managers can review HR activity without being required to approve every normal operation in advance.

The product is not intended to become a job marketplace or an online recruitment platform. Recruitment and candidate acquisition happen outside PeopleFlow. PeopleFlow starts when the organization has selected a person and needs to register that person as an employee.

### 1.2 Product goals

- Reduce the time HR spends entering employee data one record at a time.
- Support importing many employees from multiple files in one controlled process.
- Preserve the provenance of imported data: which file, sheet, row, page, or source supplied a value.
- Let HR choose the authoritative source for each field before committing official data.
- Detect possible duplicate people and conflicting information without automatically merging records.
- Read attendance data from external devices or software; do not claim to verify physical presence itself.
- Give employees a limited self-service mobile application, focused on their own information and leave requests.
- Provide managers with a complete, searchable view of HR operations and changes.
- Protect data belonging to one company from users of another company.
- Build a maintainable portfolio product with a clear path to commercial expansion.

### 1.3 Success measures

The first product release should be judged by whether it can:

- Import a test batch of 100 employee records from multiple files without entering each person manually.
- Present duplicate candidates and field-level conflicts to HR before committing data.
- Preserve the selected source and reviewer for each imported field.
- Import attendance exports, identify mapping and data-quality problems, and prepare a reviewable daily result.
- Correct an employee or attendance record without erasing its original history.
- Show managers who performed each tracked operation and what changed.
- Prevent cross-company access through API authorization and database query scoping.
- Give an employee access only to permitted self-service features and their own records.

---

## 2. Product Scope

### 2.1 Included modules

| Module | Main responsibility | Priority |
|---|---|---|
| Core HR | Company structure, employee profiles, contracts, documents, and employment history | MVP |
| Employee Onboarding | Register a person already accepted outside the system | MVP |
| Smart Data Import | Upload, parse, map, compare, review, and commit data from multiple sources | MVP differentiator |
| Attendance Management | Import raw attendance events, calculate daily records, review exceptions, and report | MVP |
| Leave Management | Leave types, policies, balances, requests, and configured approvals | Release 2 |
| Employee Self-Service | Employee profile, own attendance history, leave requests, balances, documents, and notifications | Release 2 |
| Performance Management | Review cycles, goals, evaluations, and development plans | Later release |
| Reports & Analytics | HR and management dashboards across modules | Incremental |
| Data Governance & Audit | Audit history, import/export provenance, manager review, and security events | MVP foundation |

### 2.2 Explicitly out of scope

- Publishing vacancies or job advertisements.
- Receiving public job applications or operating as a LinkedIn-like recruitment platform.
- Candidate pipeline management, interview scheduling, or applicant tracking.
- Employee mobile check-in/check-out or GPS-based attendance claims.
- Payroll calculation, tax calculation, social insurance calculation, or bank salary transfers in the initial product.
- Automatic acceptance of external data as verified truth.
- Automatic merging of similar employee records.
- Automatic deletion of source data or audit history merely because an employee is archived.

CV parsing is included only as a way to extract candidate/employee information during onboarding. It is not a recruitment module and must not rank or select job applicants.

### 2.3 Target market strategy

The product is intended to be configurable for organizations of different sizes and activities. That is a long-term product direction, not a promise that every industry-specific rule will be supported in the first release.

The first reference scenario should be a small or medium company with:

- One company tenant, optionally with multiple branches.
- A manageable number of departments and job positions.
- HR users and one authorized manager responsible for oversight.
- Employee records imported from spreadsheets/forms/documents.
- Attendance data exported from a biometric device or external attendance system.

The architecture should not prevent later support for larger organizations, but the MVP should prove one complete workflow before adding enterprise complexity.

---

## 3. Platforms and Application Responsibilities

The solution will be organized with **.NET Aspire** as the development orchestration and observability layer, and will contain separate application projects:

1. **Blazor Web Application:** the primary HR, manager, and company-administration interface.
2. **ASP.NET Core Web API:** the authoritative application boundary for business operations and data access.
3. **.NET MAUI Mobile Application:** an employee-only self-service client. It is not an HR administration app.
4. **Aspire AppHost:** starts and coordinates the local solution resources during development.
5. **Service Defaults projects:** shared Aspire telemetry, health, resilience, and service-discovery configuration where appropriate.
6. **Background Worker:** processes large imports, file parsing, report jobs, and other long-running tasks.

Aspire does not replace Blazor, MAUI, or ASP.NET Core. They remain distinct projects that are connected and orchestrated through the Aspire AppHost. MAUI-to-Aspire integration is currently documented by Microsoft as a preview capability; implementation must pin compatible package versions and must not make the business application dependent on preview-only behavior. See the technical document for the fallback approach.

### 3.1 Web application users

- HR Specialist
- HR Manager / Authorized Oversight Manager
- Department Manager (limited scope)
- Company Admin
- Super Admin (platform operations; preferably separated from tenant business data)

### 3.2 Mobile application users

The mobile application is for **employees only**. Its scope is limited to:

- Sign in and sign out.
- View own profile and employment information permitted by policy.
- View own leave balance.
- Submit leave requests and follow their status.
- View own approved attendance history.
- View permitted documents and notifications.
- Submit a request to correct personal information.

The mobile app must not expose HR administration, bulk import, employee creation, attendance editing, audit administration, company settings, or manager-wide employee access. It must not provide check-in/check-out.

---

## 4. Roles, Permissions, and Responsibility Model

### 4.1 HR Specialist

HR Specialist is the normal operator of HR data. Subject to assigned permissions, the role can:

- Create and update employee records.
- Start single or bulk onboarding.
- Upload and process source files.
- Resolve possible duplicate matches.
- choose the authoritative source for each imported field.
- Approve the HR import/employee record and commit it.
- Manage attendance imports, review calculated records, and make reasoned adjustments.
- Manage leave requests and employee leave information according to company policy.
- Create exports when authorized.

HR Specialist does not need a second person's approval for every ordinary employee import, update, or attendance correction. The HR user is accountable for the action and it is recorded automatically.

### 4.2 HR Manager / Authorized Oversight Manager

This role has oversight capabilities, not a mandatory pre-approval requirement for ordinary operations.

It can:

- View relevant HR operations across its authorized company scope.
- Compare old and new values.
- Review import batches, source files, decisions, and rejected rows.
- Review attendance changes and leave actions.
- Review exports and sensitive-data access events where permitted.
- Mark an event as reviewed, flag it, add a note, or request a correction.
- Review whether an HR user ignored warnings or overrode a conflict.

The manager's review action must create its own audit event. The manager must not be able to rewrite or erase the original event.

### 4.3 Department Manager

A Department Manager sees only the employees and processes assigned to the permitted department scope. The role may approve leave requests if company policy configures it as an approver. This is separate from the HR data-import approval model.

### 4.4 Company Admin

Manages tenant users, roles, permissions, branches, departments, and company configuration. Company Admin does not automatically receive unrestricted access to sensitive employee documents or audit storage; those permissions must be explicit.

### 4.5 Employee

Can access only the employee's own permitted data and self-service requests. The employee cannot directly change the official employee master record.

### 4.6 Super Admin

Manages the platform and tenant provisioning. Platform support access to tenant personal data must be exceptional, permission-controlled, and audited.

### 4.7 Authorization principles

Use RBAC for roles plus fine-grained permissions and data scope. A role name alone is insufficient. For example, two Department Managers may have identical permissions but different department scopes.

Every API request that accesses tenant data must derive the tenant/company context from the authenticated server-side identity and membership. Never trust a CompanyId supplied by the browser or mobile client as proof of access.

---

## 5. Core HR Functional Requirements

### 5.1 Company structure

The system must support:

- Company profile and settings.
- Multiple branches per company.
- Departments and optional parent/child department hierarchy.
- Job positions and optional job grades.
- Reporting relationships and direct managers.
- Company-specific workweek, timezone, language, and default policies.

### 5.2 Employee profile

Employee profile sections:

**Personal information**
- Full name.
- Date of birth.
- Gender, only where legally/operationally required.
- National identity/passport reference, stored and displayed with strict access controls.
- Phone and email.
- Address.
- Emergency contact, where required.

**Employment information**
- Employee code (unique within company).
- Hire date.
- Branch.
- Department.
- Job position.
- Direct manager.
- Employment type.
- Employment status.
- Work schedule and leave policy assignment.

**Documents**
- Employment contract.
- Identity document.
- Qualifications/certificates.
- Other company-required documents.

**History**
- Department and position changes.
- Manager changes.
- Contract changes.
- Status changes.
- Relevant corrections and references to audit events.

### 5.3 Employee status and onboarding status are separate

Do not overload one status column for unrelated concepts.

Suggested onboarding statuses:

`Draft -> NeedsInformation -> ReadyForHRApproval -> Completed`

Suggested employment statuses:

`Active`, `Suspended`, `Terminated` (and other explicit states only when needed).

Approved leave is represented in leave records; it should not automatically change the employee's employment status.

---

## 6. Employee Onboarding and Bulk Registration

### 6.1 Entry point

The process begins after the company has selected a person outside PeopleFlow. HR may register one person manually or process a batch of accepted people.

### 6.2 Supported initial sources

- Excel workbooks (`.xlsx`).
- CSV files.
- Exported Google Forms/Google Sheets data (file-based first; direct Google API integration later).
- PDF and Word CVs/documents (extraction support introduced after structured spreadsheet import is stable).
- ZIP collections of documents, subject to safe archive inspection and extraction limits.
- HR-entered values for fields not present in sources.

### 6.3 Import process

1. HR creates an Import Batch and selects its purpose (employee onboarding, employee update, attendance, etc.).
2. HR uploads one or more files.
3. Files enter quarantine storage and are inspected for type, size, archive limits, and malware.
4. Safe files are parsed in an isolated worker.
5. Extracted columns/fields are mapped to PeopleFlow fields.
6. Values are normalized for comparison (dates, whitespace, phone formatting, names, etc.).
7. The system searches for possible existing employees and duplicate records.
8. HR reviews identity matches and determines whether a record is a new employee or an existing employee.
9. HR selects the source for each important field or enters a new value.
10. System validates required fields and business rules.
11. HR approves the batch or selected valid rows.
12. The system commits the accepted records transactionally and records audit events.
13. The batch summary shows accepted, rejected, skipped, and unresolved records.

### 6.4 HR owns identity resolution

The matching engine may produce candidates and explain match signals, such as matching identity reference, phone, email, date of birth, employee code, or normalized name. It must not automatically merge two people or automatically create an official employee record based only on similarity.

Possible outcomes:

- **Existing employee:** HR confirms that incoming data belongs to an existing person, then chooses which fields to update.
- **New employee:** HR confirms that this is a new person and approves creation.
- **Needs investigation:** the record remains on hold until HR has enough information.
- **Not a duplicate:** HR rejects the suggested match; the decision and reason are recorded.

Name similarity alone is not proof of identity. Contact information can change or be shared. National identity values are sensitive and must be handled with stricter access, masking, and retention rules.

### 6.5 Field-level source selection

For every imported field requiring provenance, the review workspace should show:

- Candidate values from each source.
- Original source file name.
- Sheet and row number, or document page/section when available.
- Extracted/normalized value.
- Extraction confidence where an automated parser is used.
- Selected value.
- Whether HR typed a replacement value.
- HR user and selection time.

HR selects the official value for each field. The system may suggest a source but must not silently choose a winner when sources conflict.

### 6.6 Field mapping templates

HR can save a mapping template for a recurring supplier/company export. The template maps source column names to PeopleFlow fields and may include parsing rules. The system must still validate every incoming file; a saved template is not proof that every future file is correct.

### 6.7 Import states

Suggested batch states:

`Created`, `Uploaded`, `Scanning`, `Processing`, `NeedsReview`, `ReadyToCommit`, `PartiallyCommitted`, `Completed`, `Failed`, `Cancelled`.

Suggested row states:

`Pending`, `Valid`, `MissingData`, `Conflict`, `PossibleDuplicate`, `Rejected`, `Approved`, `Committed`, `Skipped`.

### 6.8 Idempotency

Repeated upload or retry must not create duplicate employees or duplicate attendance events. Use stable source identifiers when available, file hashes as a supporting signal, and business-level idempotency checks. A file hash alone is not sufficient because two different exports may contain overlapping records.

---

## 7. Attendance Management

### 7.1 Product responsibility

PeopleFlow is a consumer and processor of attendance data. It does not prove that a person physically attended. It records the source that supplied a check-in/check-out event and exposes its review status.

No employee mobile check-in/check-out feature is included.

### 7.2 Sources

- Biometric/fingerprint device export files.
- External attendance software exports.
- Excel/CSV files.
- Future direct device/API adapters where technically supported.
- Manual correction/exception entries performed by HR.

### 7.3 Processing workflow

1. HR uploads or receives an attendance file.
2. File is scanned and parsed.
3. Source columns are mapped (employee code, event timestamp, direction, device/event id, etc.).
4. Events are matched to employees using explicit identifiers; uncertain matches go to review.
5. Duplicate events are detected.
6. Work schedules, shifts, breaks, holidays, and approved leave are applied.
7. Daily attendance results are calculated.
8. Missing/ambiguous records and exceptions are highlighted.
9. HR reviews and confirms valid results or creates reasoned adjustments.
10. HR finalizes the attendance period.
11. Reports are generated from the appropriate finalized dataset.

### 7.4 Raw events are immutable

The original device/source event must be retained. Corrections must be represented as separate adjustment records or corrected projections that reference the original event. Never overwrite the raw event in place.

A correction must record the old and new effective values, reason, actor, timestamp, and source reference.

### 7.5 Attendance calculation concepts

- Scheduled start/end.
- Actual source events.
- Paid/unpaid breaks.
- Work duration.
- Late arrival.
- Early departure.
- Missing check-in/out.
- Absence classification.
- Overtime candidate/approved overtime.
- Shift crossing midnight.
- Grace period and rounding rules.
- Holidays and approved leave.

These values depend on configurable company policies. A late check-out is not automatically approved overtime. No punch is not automatically proof of absence; device outage, missing file data, approved leave, or an unusual shift may explain it.

### 7.6 Review and finalization

HR may bulk-confirm clean records and focus on exceptions. Manual adjustments require a reason. Finalizing a period should be permission-controlled and should create a traceable finalization event. Reopening a finalized period, if allowed, must itself be audited and may require a recorded reason.

### 7.7 Attendance reports

- Daily attendance.
- Monthly attendance.
- Employee attendance history.
- Late arrival and early departure.
- Missing punches.
- Absence and exceptions.
- Overtime candidates/approved overtime.
- Department/branch summaries.
- Import batch and source quality reports.

---

## 8. Leave Management

### 8.1 Functions

- Configure leave types.
- Configure company leave policies.
- Assign policies to employees/groups.
- Calculate and display leave balances.
- Submit, review, approve, reject, cancel, or withdraw requests.
- Record balance movements in a ledger.
- Connect approved leave to attendance processing.
- Notify the employee and configured approvers.

### 8.2 Leave workflow

1. Employee submits a request from the employee portal/mobile app or an authorized HR user enters it on behalf of the employee.
2. System validates date ranges, overlap, policy, and available balance where applicable.
3. Request is routed according to the company's configured approval workflow.
4. Approver acts (for example, Department Manager then HR, or HR only, depending on company configuration).
5. Approved request creates a balance transaction and is considered by attendance calculations.
6. Employee receives the result.

Leave approval is a business workflow and is separate from the HR data-import model. The decision that HR alone approves employee-data imports does not mean every leave request must be HR-only; leave approvals remain configurable.

### 8.3 Balance integrity

Do not store only a manually editable number. Preserve a transaction history for accrual, allocation, approved leave, cancellation, adjustment, and carry-over. Recalculate or reconcile the displayed balance from ledger entries according to the policy.

---

## 9. Employee Self-Service (Mobile and Web)

### 9.1 Mobile purpose

The MAUI app is an employee self-service app only. It is not the HR system's mobile administration console.

### 9.2 Included mobile functions

- Authentication.
- Own home dashboard.
- Own personal and employment profile (read-only, except correction request).
- Own leave balance.
- Create leave request.
- View leave request status/history.
- View own attendance history after HR processing/finalization, with status labels.
- View permitted employee documents.
- Receive notifications.
- Submit personal-data correction request.
- Sign out and manage basic app preferences.

### 9.3 Excluded mobile functions

- Employee check-in/check-out.
- HR employee creation/editing.
- Bulk employee import.
- Attendance file import/editing/finalization.
- Manager-wide HR monitoring.
- Audit log administration.
- Company settings or permission administration.
- Payroll actions.

### 9.4 Employee privacy boundary

Every mobile API request must be scoped to the authenticated employee identity. The mobile client must not be able to supply another EmployeeId to view another employee's records. Server-side authorization must resolve the employee membership from the authenticated user.

---

## 10. Performance Management

### 10.1 Functions

- Create performance cycles.
- Select participating employees or departments.
- Define review templates and criteria.
- Set goals and KPIs.
- Record progress updates.
- Allow employee self-assessment where enabled.
- Allow manager evaluation.
- Allow HR review and closure.
- Produce results and development plans.

### 10.2 Workflow

`Create Cycle -> Select Participants -> Assign Template -> Set Goals -> Self Assessment -> Manager Assessment -> HR Review -> Finalize Results -> Development Plan -> Close Cycle`

Performance results are sensitive employee information and require separate permissions and audit events.

---

## 11. Reports and Analytics

### 11.1 HR dashboard

- Total and active employees.
- Employees by branch, department, position, and status.
- Upcoming contract milestones where tracked.
- Attendance summaries and exceptions.
- Leave requests and balances.
- Performance-cycle completion.
- Import batch health and data conflicts.

### 11.2 Manager oversight dashboard

- HR activity volume.
- Employee create/update/archive actions.
- Sensitive field changes.
- Attendance corrections.
- Import batches with unresolved conflicts or overrides.
- Data exports and downloads.
- Security alerts.
- Events awaiting manager review.

### 11.3 Report trust labels

Reports should distinguish:
- Raw/imported data.
- Processed but not reviewed data.
- HR-confirmed data.
- Finalized period data.

Do not present provisional or incomplete results as final company facts.

---

## 12. Data Governance, Audit, and Manager Oversight

### 12.1 Responsibility model

- HR executes and approves ordinary HR data operations within assigned permissions.
- There is no mandatory second-person approval for every normal employee import or update.
- The manager has access to a review dashboard and can inspect activity after it occurs.
- A manager can mark an event reviewed, flag it, add a note, or request correction.
- Manager review does not erase or alter the original event.
- Leave approvals remain configurable as a separate business workflow.

### 12.2 Events to record

- Create, update, archive, and deletion/anonymization operations.
- Import batch creation, upload, scan, processing, mapping, source choice, approval, rejection, commit, and failure.
- Attendance import, adjustments, review, finalization, reopening, and export.
- Leave submission, approval, rejection, cancellation, balance adjustment, and policy changes.
- Employee account changes and permission changes.
- Sensitive-data access where legally and operationally justified.
- Data export generation and downloads where observable.
- Failed access and security events.
- Manager review, flag, notes, and correction requests.

### 12.3 Audit event contents

Each event should contain, as applicable:

- Event ID.
- Company/Tenant ID.
- Actor user ID and role/context.
- Action type.
- Entity type and entity ID.
- Timestamp in UTC and display timezone.
- Reason/comment.
- Request/correlation ID.
- Source/import batch/file/row reference.
- Changed field names.
- Before/after values for allowed fields.
- Outcome (succeeded, rejected, failed).
- Integrity metadata (hash/signature reference).

Do not copy secrets, full identity numbers, passwords, access tokens, or unnecessary sensitive document contents into ordinary audit payloads. Mask or encrypt sensitive values and apply field-specific access controls.

### 12.4 Audit protection

- Application users cannot update or delete audit events through normal product APIs.
- Audit writing should be part of the same transaction as the business operation where feasible.
- For asynchronous or external audit storage, use an outbox pattern so a business change is not committed without a durable audit-delivery record.
- Replicate/anchor audit data to a separate protected store with restricted write/delete permissions and retention controls.
- Use hash chaining or periodic digital signatures to detect tampering; hash chaining alone is not a complete defense against a privileged database administrator rewriting the entire chain.
- Back up audit data and test restoration.
- Record privileged access to audit infrastructure.

### 12.5 Data ingress: what entered the system

For every import file, retain metadata such as original filename, uploader, upload time, detected file type, file size, SHA-256 hash, source type, scan result, batch ID, record counts, processing result, approver, and source row/page references.

### 12.6 Data egress: what left the system

For every export, record requester, authorized company scope, data type, filters, selected columns, record count, generation time, download time where observable, export file hash, purpose, and delivery recipient if sent through the application.

Use watermarking for sensitive exports where useful. The system cannot guarantee visibility into screenshots, manual copying, or a file transferred after it has been downloaded outside the application; reduce that risk with least privilege, masking, device/storage controls where available, and organizational policy.

### 12.7 Manager oversight does not prove truth

An audit trail proves what the system recorded: who acted, when, on which record, and which source was selected. It does not prove that a CV, identity document, qualification, or statement is authentic. Verification against trusted independent sources and conflict-of-interest policy remain organizational responsibilities.

---

## 13. Security, Privacy, and File Safety

### 13.1 File upload security

- Store uploads in private quarantine storage, not public web root.
- Validate extension and actual file signature/content type.
- Apply file size, archive depth, decompressed size, page count, and processing-time limits.
- Scan for malware before parsing.
- Do not run Office macros or embedded scripts.
- Parse files in a restricted worker with least privilege.
- Treat document text as data, never as executable instructions.
- Reject malformed, encrypted, unsupported, or suspicious files with a traceable result.
- Keep original files immutable during processing; store derived artifacts separately.

### 13.2 Authentication and authorization

- Individual user accounts; no shared HR accounts.
- MFA for privileged roles where possible.
- Secure session/token handling.
- Least-privilege permissions.
- Server-side tenant and employee scope checks.
- Rate limiting and account-protection controls.
- Sensitive-data access logging.

### 13.3 Encryption and secrets

- HTTPS/TLS in transit.
- Encryption at rest for database backups and sensitive file storage.
- Secret storage through environment-specific secret stores; never commit production secrets.
- Separate encryption keys from the database where possible.
- Key rotation and recovery procedures.

### 13.4 Privacy and retention

Define retention rules by data category: active employee records, former employee records, source CVs, identity documents, attendance source files, import working data, audit metadata, and export artifacts. Do not retain personal files forever merely because audit records exist. Support legal hold and authorized deletion/anonymization workflows where required, while preserving only the audit evidence that may lawfully be retained.

### 13.5 Security boundaries

The API is the security boundary. Hiding a button in Blazor or MAUI is not authorization. Each endpoint must check role, permission, tenant, record scope, and state-transition rules.

---

## 14. High-Level Data Model

The full column-level schema is maintained in the Technical Implementation document. Main entity groups are:

### Core HR

`Company`, `Branch`, `Department`, `JobPosition`, `Employee`, `EmployeeContact`, `EmploymentContract`, `EmployeeDocument`, `EmployeeHistory`, `EmployeeOnboardingDraft`.

### Import and provenance

`ImportBatch`, `ImportFile`, `ImportRow`, `ImportFieldMapping`, `ImportFieldCandidate`, `ImportIssue`, `ImportDecision`, `ImportCommit`.

### Attendance

`AttendanceSource`, `AttendanceImportBatch`, `AttendanceRawEvent`, `AttendanceDailyRecord`, `AttendanceAdjustment`, `WorkShift`, `WorkSchedule`, `EmployeeSchedule`, `AttendancePolicy`, `AttendancePeriod`, `Holiday`.

### Leave

`LeaveType`, `LeavePolicy`, `EmployeeLeavePolicy`, `LeaveBalanceAccount`, `LeaveBalanceTransaction`, `LeaveRequest`, `LeaveApprovalStep`, `LeaveApprovalAction`.

### Performance

`PerformanceCycle`, `ReviewTemplate`, `ReviewCriterion`, `PerformanceGoal`, `GoalProgress`, `PerformanceReview`, `ReviewScore`, `DevelopmentPlan`.

### Identity and authorization

`ApplicationUser`, `CompanyMembership`, `Role`, `Permission`, `UserRole`, `RolePermission`, `UserPermission` (or the selected Identity equivalents).

### Audit and security

`AuditEvent`, `AuditEventDetail`, `AuditReviewAction`, `DataExport`, `DataExportDownload`, `SensitiveDataAccessEvent`, `SecurityEvent`, `OutboxMessage`.

### Shared

`Notification`, `NotificationPreference`, `StoredFile`, `CompanySetting`.

All tenant-owned data must have a clear company ownership path. Enforce company consistency in both application logic and database constraints where practical.

---

## 15. Business Rules That Must Be Explicit

1. HR chooses the authoritative value for each imported employee field.
2. No automatic employee merge.
3. No official employee creation from an unreviewed import row.
4. Possible duplicate detection creates a review task, not a final identity decision.
5. Each imported field retains source provenance.
6. A manual HR value is identified as manually entered, not falsely attributed to a file.
7. Every important mutation produces an audit event.
8. Corrections create new history; they do not erase the previous action.
9. Attendance raw events remain immutable.
10. Attendance calculations are policy-driven and distinguish provisional from finalized values.
11. Missing attendance data is not automatically treated as confirmed absence.
12. Late check-out is not automatically approved overtime.
13. Approved leave is considered by attendance calculations.
14. Leave balances use an auditable transaction ledger.
15. Mobile users can access only their own permitted employee data.
16. Manager oversight is post-action review, not mandatory second approval of normal HR operations.
17. Company and department scopes are enforced on the server.
18. Audit logs are not editable through normal product functions.
19. Export operations are auditable and least-privilege controlled.
20. Source files are untrusted until they pass security inspection.

---

## 16. MVP Acceptance Criteria

### Core HR and onboarding

- HR can create a company structure and employee record.
- HR can upload multiple Excel/CSV files into one onboarding batch.
- System can map source columns and show unmapped columns.
- System can present possible duplicate employees and explain matching signals.
- HR can mark a record as new, existing, or needing investigation.
- HR can select a source for each supported field.
- HR can approve valid rows in bulk while leaving conflicted rows unresolved.
- Committed employee records have source and audit references.

### Attendance

- HR can import at least one defined attendance export format.
- The parser preserves raw events and source-row references.
- Reimporting the same batch does not create duplicate events.
- Employee code mismatches and missing punches are reported.
- Daily calculations apply work schedules and approved leave.
- HR can correct a result with a reason without overwriting the raw event.
- A period can be finalized and the action audited.

### Audit and manager oversight

- Create/update/archive/import/export events are recorded.
- Before/after values are available for authorized fields.
- Manager can search by actor, employee, action, and date.
- Manager can mark reviewed, flag, or request correction.
- Original events remain unchanged after a manager note or HR correction.
- Regular HR/API users cannot update or delete audit events.

### Security

- Cross-tenant API requests are denied.
- Employee mobile account cannot retrieve another employee's records.
- Unauthorized HR functions are denied at the API level.
- Unsafe or unsupported files are rejected before parsing.
- Secrets are not stored in source control.

---

## 17. Delivery Strategy

Recommended order:

1. Product requirements, business rules, and ERD.
2. Aspire solution foundation, API, authentication, tenant isolation, and audit infrastructure.
3. Core HR single-record operations.
4. Excel/CSV bulk onboarding and field-level source selection.
5. Attendance import, raw events, processing, review, and reporting.
6. Manager oversight dashboard.
7. Leave policies, balances, requests, and approvals.
8. Employee mobile self-service.
9. Performance management.
10. Advanced CV parsing, Google API integration, device adapters, analytics, and production hardening.

Do not begin by implementing every planned module at once. Complete one vertical workflow end-to-end, including its permissions, validation, audit, and tests, before adding the next.

---

## 18. Open Decisions for Detailed SRS

These are not product-direction conflicts; they are operational rules to settle before implementation:

- Exact leave approval patterns by company.
- Exact leave accrual, carry-over, and balance calculation rules.
- Shift, break, grace-period, rounding, and overtime calculation rules.
- Required onboarding documents per employment type.
- Duplicate matching thresholds and review UI behavior.
- Which fields require independent document verification.
- Attendance period closing/reopening permissions.
- Data retention periods by category and jurisdiction.
- First supported attendance device/export formats.
- Direct Google Sheets API integration versus file export in the first release.
- Which manager roles may see sensitive audit details.
- Whether a future payroll module will consume finalized attendance/leave data.

---

## 19. Product Definition of Done

A module is not complete merely because its CRUD screens work. It is complete only when:

- Its requirements and business rules are documented.
- Its user permissions and tenant scope are enforced in the API.
- Its data changes are validated.
- Its audit events are recorded.
- Its failure and retry behavior is understood.
- Its UI has loading, empty, success, validation, and failure states.
- Its business rules are covered by automated tests.
- Sensitive information is masked/protected.
- A manager can review relevant operations without changing original history.

---

## 20. Official Technical References

- [Aspire AppHost overview](https://learn.microsoft.com/dotnet/aspire/fundamentals/app-host-overview) — AppHost models and orchestrates project resources.
- [Aspire Service Defaults](https://learn.microsoft.com/dotnet/aspire/fundamentals/service-defaults) — telemetry, health checks, service discovery, and resilience defaults.
- [.NET MAUI integration with Aspire](https://learn.microsoft.com/dotnet/maui/data-cloud/aspire-integration) — MAUI service defaults and AppHost integration; check the current preview status and compatible package versions before implementation.
- [Aspire deployment overview](https://learn.microsoft.com/dotnet/aspire/deployment/overview) — publish/deploy pipeline concepts.
