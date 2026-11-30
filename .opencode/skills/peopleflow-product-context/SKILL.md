---
name: peopleflow-product-context
description: Load the authoritative PeopleFlow HR product decisions and constraints before planning or implementing any feature, architecture change, workflow, database model, API, or UI.
---

# PeopleFlow HR — Product Context

Before changing code, inspect the repository and read these project documents when present:
- `Documentation/01_PeopleFlow_HR_Product_Definition.md`
- `Documentation/02_PeopleFlow_HR_Technical_Architecture_and_Implementation.md`
- `Documentation/03_PeopleFlow_HR_UI_UX_Design_System.md`
- `Documentation/04_PeopleFlow_HR_Theme_Styles_and_Animations.md`

Do not assume the planned architecture is already implemented. Inspect the current solution and follow existing conventions where they do not conflict with these approved product constraints.

## Product identity

PeopleFlow HR is a multi-company HR management platform. It is a portfolio project designed to be configurable for different companies, beginning with realistic small/medium-company scenarios. The initial architecture is a Modular Monolith with Clean Architecture boundaries, not microservices by default.

## Product modules

- Core HR: companies, branches, departments, job positions, employee records, contracts, documents and employment history.
- Employee onboarding: register people accepted through external recruitment channels.
- Smart Data Import: collect, parse, normalize, map, compare, stage and review data from multiple sources.
- Attendance: ingest external attendance records, calculate summaries and let HR review/confirm them.
- Leave Management: policies, balances, requests and configurable approvals.
- Employee Self-Service (ESS): limited employee-facing functions.
- Performance Management: cycles, goals, evaluations and development plans.
- Reports & Analytics.
- Data Governance & Audit.

## Non-negotiable product rules

1. PeopleFlow is not LinkedIn or an applicant tracking/recruitment marketplace. Do not build job publishing, candidate sourcing or external applicant acquisition. The product starts after a person is accepted externally.
2. The MAUI application is for employees only. It exposes only authorized self-service operations such as viewing their own allowed information and requesting/tracking leave.
3. There is no employee mobile check-in/check-out feature. Attendance comes from HR entry or external files/devices/systems.
4. External files and extracted values are untrusted. A successful parse or malware scan does not prove business information is true.
5. Never auto-merge, auto-create or auto-update an official employee record based on a similarity guess. HR resolves possible duplicates and decides whether the person is new or existing.
6. HR selects the accepted source/value per field, may enter a manual correction, and approves staged employee data before it becomes official.
7. Attendance raw source events remain unchanged. HR reviews calculated records and makes explicit, reasoned adjustments; never silently overwrite source events.
8. HR users execute and approve ordinary HR data operations. Do not require a second manager approval for every routine import or edit.
9. Managers have oversight: they can inspect permitted HR activity, before/after changes, source/provenance, imports, exports and flagged activity. Manager review is not a precondition for every ordinary operation.
10. Important create, update, archive/delete, approval, import, export, permission-change and sensitive-data-access events must be audited.
11. Audit records must not be editable/deletable through ordinary application roles. Use append-only application behavior and independently protected/tamper-evident storage for production.
12. Prefer archive/soft delete for employee and operational history. Never cascade-delete records needed for audit, attendance, leave, contracts or legal retention.
13. Multi-tenancy is core: users must never access another company's data by changing IDs, filters, routes or payloads.
14. Payroll is outside the current scope unless the user explicitly changes the decision.

## Technology direction

The intended solution uses .NET Aspire for local orchestration, ASP.NET Core Web API, Blazor Web, .NET MAUI employee app, SQL Server, EF Core and background processing. Aspire is orchestration, not the application architecture. Start with a Modular Monolith.

MAUI/Aspire integration can be version-dependent or preview. The MAUI app must remain runnable independently against a configured API base URL; do not make the product depend on preview integration.

## Working method

- Make the smallest coherent change that fits the existing codebase.
- Before broad changes, identify affected projects/layers and explain the plan.
- Do not invent undecided business rules. Call out unresolved rules and choose safe explicit defaults only when necessary.
- For data-changing features, consider tenant scope, authorization, validation, audit, concurrency, idempotency, failure recovery and tests together.
- Update relevant documentation when product or technical decisions change.
