---
name: aspire-solution-orchestration
description: Configure the PeopleFlow .NET Aspire solution, AppHost, service defaults, API, worker, SQL Server resources and local development orchestration.
---

# .NET Aspire Solution Orchestration

Use when adding/removing solution projects, configuring AppHost resources, service discovery, health checks, telemetry or local service orchestration.

## Aspire's responsibility

Aspire is the development orchestration and observability layer. It is not a replacement for Clean Architecture, business modules or ASP.NET Core API.

Expected components may include:
- `PeopleFlow.AppHost`: local development resources and project orchestration.
- `PeopleFlow.ServiceDefaults`: shared observability, health checks and service configuration where appropriate.
- `PeopleFlow.Api`: ASP.NET Core API.
- `PeopleFlow.Worker`: background imports, exports and scheduled work.
- SQL Server development resource or configured external database.
- `PeopleFlow.Web`: Blazor Web app.
- `PeopleFlow.Mobile`: .NET MAUI employee app, independently runnable against the API.

## Rules

1. Inspect installed .NET SDK, Aspire workload/packages and repository versions before changing project files. Never assume latest package versions.
2. Keep AppHost limited to orchestration; put no business code there.
3. Keep secrets out of source control. Use user-secrets or an approved secret provider.
4. Use service discovery/configuration where appropriate; do not hardcode machine-specific URLs.
5. Configure health checks and OpenTelemetry through ServiceDefaults where suitable.
6. Add resources/project references explicitly and explain each dependency.
7. Keep local development reproducible with documented commands.
8. Do not add Redis, brokers or containers without a real requirement.
9. MAUI/Aspire integration is version-dependent and may be preview. Keep MAUI runnable independently with a configurable API base URL.
10. Never commit SQL credentials, signing keys or API secrets.

## Workflow

1. Inspect `.sln`, `.csproj`, AppHost and ServiceDefaults.
2. Confirm SDK/package compatibility.
3. Add one resource/project at a time.
4. Configure health and telemetry.
5. Run restore/build and start AppHost.
6. Verify resources/endpoints and document startup.
7. Add tests for configuration-dependent behavior where practical.

When changing Aspire setup, report projects/resources changed, package versions/assumptions, run commands, MAUI standalone setup, required secrets and actual verification results.
