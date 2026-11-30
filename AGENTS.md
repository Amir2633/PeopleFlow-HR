# PeopleFlow HR — Repository Rules for AI Agents

This file is the repository-wide engineering contract. Read it before changing code.

## Source of truth

Read these project documents before implementation:

1. `Documentation/01_PeopleFlow_HR_Product_Definition.md`
2. `Documentation/02_PeopleFlow_HR_Technical_Architecture_and_Implementation.md`
3. `Documentation/03_PeopleFlow_HR_UI_UX_Design_System.md`
4. `Documentation/04_PeopleFlow_HR_Theme_Styles_and_Animations.md`

The product and technical decisions in these documents outrank assumptions made by an agent or generic examples found online. Skills are supporting implementation guidance, not permission to change product scope.

If two documents conflict, do not silently choose. Report the conflict, prefer the more specific and latest explicit product decision, record the resolution in `Documentation/Implementation/DECISIONS.md`, and update the affected document only when the resolution is clear.

## Product invariants

- The solution is an Aspire-orchestrated .NET solution containing the API, Blazor web application, supporting workers/services, and a .NET MAUI employee application. Aspire orchestration of MAUI may be platform/preview constrained; the mobile app must remain independently buildable and must consume the API rather than connect directly to the database.
- Use C#, ASP.NET Core Web API, Blazor, .NET MAUI, EF Core, and SQL Server as specified by the technical documentation.
- Start with a Modular Monolith and clear Clean Architecture boundaries. Do not introduce microservices without a documented, approved reason.
- The MAUI application is for employees only. It exposes only employee self-service capabilities granted to the signed-in employee, such as profile viewing, attendance history viewing, leave requests, leave balance, documents, and notifications. It must not expose HR administration, manager-wide data, bulk import, employee management, or mobile check-in/check-out.
- Recruitment publishing, job-board functionality, applicant intake, and LinkedIn-like recruitment are outside product scope. The system starts when a person has been accepted externally and HR registers/onboards that person.
- Attendance is imported from external devices/files/systems or entered by authorized HR staff. Do not build employee mobile check-in/check-out or claim that imported records prove physical presence.
- External files and extracted values are untrusted until validated and approved by authorized HR. Never auto-merge possible duplicate employees or silently choose conflicting field values. HR chooses the source/value for each official field.
- Preserve raw import files, source provenance, original attendance events, import batches, and traceability references according to retention/privacy rules.
- HR executes and approves normal HR data operations. Do not add mandatory second-person approval to every operation. Authorized managers receive oversight: review activity, see permitted before/after values, flag activity, request correction, and track resolution.
- Audit events must be append-only through the application. Never provide normal users with an edit/delete operation for audit history. Hash chaining alone is not sufficient; follow the documented independent protected storage/integrity design where implemented.
- Log security-relevant failures, imports, exports, sensitive-data access, creates, updates, archive/delete actions, approvals, corrections, and permission changes as required by the documentation.
- Prefer archive/soft-delete for employee and business records. Do not hard-delete historical attendance, leave, import evidence, or audit history through normal UI flows.
- Enforce tenant isolation on the server and database boundaries. Never trust a client-supplied CompanyId/TenantId without authorization against the authenticated identity.
- Never use real employee personal data in samples, tests, screenshots, or seed data. Use clearly synthetic data.
- Respect the approved UI design system, both light and dark themes, Arabic RTL and English LTR, responsive behavior, accessibility, reduced-motion preferences, and documented animations.

## Engineering quality

- Inspect the existing repository and git status before editing. Preserve user changes and existing conventions.
- Implement vertical slices that compile and can be tested. Avoid placeholder-only pages, fake success states, empty handlers, or endpoints that return hard-coded demo data as if it were production behavior.
- Keep domain rules out of UI components and controllers. Use application use cases/services and domain validation.
- Use DTOs/contracts at API boundaries. Do not expose EF entities directly from public endpoints.
- Add validation, authorization, tenant scoping, audit behavior, and tests whenever a feature changes persisted or sensitive data.
- Use database transactions for multi-record operations that must succeed or fail together. Make bulk imports idempotent and safe to retry.
- Do not silently swallow exceptions. Return safe user-facing errors and log diagnostic details without leaking sensitive information.
- Keep documentation and implementation aligned. Record assumptions and unresolved decisions rather than inventing high-impact business rules.
- Run relevant format, build, unit, integration, and security tests after meaningful changes. Do not claim success unless the relevant command actually passed.
- If a platform workload, SDK, database, Docker runtime, provider, or external credential is unavailable, identify the exact blocker and continue with independent work where possible.

## Safety and change control

- Never read or print secret values from `.env`, `appsettings.*` secret sections, user secrets, connection strings, certificates, or credentials. Use placeholders and document required configuration keys.
- Never run `git push`, deploy to a production environment, delete a database, drop tables, remove migrations, reset user data, or run destructive scripts.
- Do not alter production data. Local schema migrations may be created, but applying them to a real/shared database requires explicit human approval.
- Ask before adding paid services, cloud resources, third-party APIs requiring credentials, or packages with meaningful licensing/security implications.
- Do not weaken authorization, tenant isolation, audit integrity, validation, or tests just to make a build pass.
