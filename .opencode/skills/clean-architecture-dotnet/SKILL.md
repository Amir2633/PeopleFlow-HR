---
name: clean-architecture-dotnet
description: Design or implement PeopleFlow C#/.NET features using Clean Architecture boundaries inside a Modular Monolith, including Domain, Application, Infrastructure and Presentation.
---

# Clean Architecture for PeopleFlow HR

Use for solution/project structure, modules, entities, use cases, services, dependency registration and architecture reviews.

## Architectural style

Use a **Modular Monolith** with Clean Architecture boundaries. Organize by business capability inside each layer. Do not create microservices or a project-per-entity structure.

- **Domain**: business entities, value objects, enums, invariants and domain events. No dependency on EF Core, ASP.NET Core, MAUI, Blazor or Infrastructure.
- **Application**: use cases, commands/queries, DTOs, validation, authorization requirements and abstractions/ports. Depends on Domain, not Infrastructure implementations.
- **Infrastructure**: EF Core, SQL Server, Identity persistence, file storage, external integrations and background job implementations.
- **Presentation**: ASP.NET Core API, Blazor and MAUI clients. Calls Application/API contracts; contains no business rules and accesses no database directly.

## Dependency rules

1. Dependencies point inward toward Domain/Application abstractions.
2. Never inject `DbContext` into Blazor components or MAUI ViewModels.
3. Keep business calculations out of controllers, Razor components and ViewModels.
4. Do not reference Infrastructure from Domain.
5. Register implementations at the composition root.
6. Keep module boundaries explicit. Cross-module interactions use deliberate public contracts/application services, not private persistence classes.

## Use-case design

- Model user actions as focused use cases, e.g. `CreateEmployee`, `ApproveEmployeeImportBatch`, `AdjustAttendanceRecord`, `ArchiveEmployee`.
- Validate at boundaries and enforce critical invariants in Domain/Application so other clients cannot bypass them.
- Separate DTOs from EF entities.
- Return explicit validation/not-found/conflict/forbidden/concurrency outcomes.
- Keep transaction boundaries explicit, especially when business data and audit events must commit together.
- Use async I/O and cancellation tokens.

## Persistence boundaries

- Do not add a generic repository around every EF operation automatically. Add focused abstractions where they provide a meaningful boundary or test seam.
- Keep `DbContext` and EF configurations in Infrastructure.
- Configure indexes, relationships, delete behavior, precision and concurrency explicitly.
- Do not leak `IQueryable` to clients or across unclear boundaries.

## Modular Monolith rules

Suggested modules: CoreHR, Onboarding, DataImport, Attendance, LeaveManagement, Performance, Audit, Identity/Access and Notifications.

- Each module owns its rules and persistence boundary.
- Cross-module interactions must be explicit and testable.
- Prefer in-process application/domain events when appropriate; do not introduce a message broker without a real need.
- Use an outbox/durable mechanism for side effects that must not be lost.

## Workflow

1. Inspect current project references and conventions.
2. Identify the owning module and layer.
3. Explain dependency direction.
4. Implement a small vertical slice.
5. Add unit/integration tests.
6. Update architecture documentation if boundaries change.

Do not blindly copy another repository's architecture. Adapt patterns to PeopleFlow's product scope and the actual .NET SDK/packages in use.
