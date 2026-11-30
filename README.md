# PeopleFlow HR — OpenCode Autonomous Build Kit

This kit adds a single OpenCode command and three specialist subagents to the PeopleFlow HR project. It also includes the 12 PeopleFlow skills and the four project documentation files.

## What is included

```text
PeopleFlow HR repository/
├── AGENTS.md
├── Documentation/
│   ├── 01_PeopleFlow_HR_Product_Definition.md
│   ├── 02_PeopleFlow_HR_Technical_Architecture_and_Implementation.md
│   ├── 03_PeopleFlow_HR_UI_UX_Design_System.md
│   ├── 04_PeopleFlow_HR_Theme_Styles_and_Animations.md
│   └── Implementation/                 # created by the orchestrator
└── .opencode/
    ├── agents/
    │   ├── peopleflow-orchestrator.md
    │   ├── peopleflow-platform.md
    │   ├── peopleflow-experience.md
    │   └── peopleflow-quality.md
    ├── commands/
    │   └── build-peopleflow.md
    └── skills/
        ├── peopleflow-product-context/
        ├── clean-architecture-dotnet/
        ├── aspire-solution-orchestration/
        ├── aspnetcore-api-design/
        ├── efcore-sqlserver-multitenancy/
        ├── smart-data-import/
        ├── attendance-import-processing/
        ├── audit-security-governance/
        ├── blazor-ui-design-system/
        ├── maui-employee-ess/
        ├── ui-motion-accessibility/
        └── dotnet-testing-quality-gates/
```

## Install

1. Back up your current repository or make a Git commit before installing.
2. Extract this kit into the **root of the PeopleFlow repository**. Merge `AGENTS.md`, `Documentation`, and `.opencode` with existing content carefully; do not replace your existing source files or overwrite custom repository rules without reviewing the diff.
3. If `.opencode/skills` already exists, merge the 12 skill folders by ID. Keep any custom skills that are not part of this pack.
4. Make sure the four documentation files are at the exact paths shown above. If you use different paths, update `AGENTS.md`, the agents, and the command file.
5. Restart/reload OpenCode or start a new session from the repository root.
6. Check that the command and agents are discovered. Use OpenCode's agent/command picker if needed.

## Run in your browser (GitHub Codespaces)

[![Open in GitHub Codespaces](https://github.com/codespaces/badge.svg)](https://codespaces.new/Amir2633/PeopleFlow-HR?quick_start=true)

Click the badge above to launch a ready-to-use dev environment in your browser. Once the codespace loads:

```bash
dotnet run --project src/PeopleFlow.AppHost/PeopleFlow.AppHost.csproj
```

Then open the **Blazor Web** endpoint from the Aspire dashboard (port 5100).

## The single command

From the PeopleFlow repository root, run:

```text
/build-peopleflow
```

This starts the resumable build workflow: preflight first, then the next unblocked vertical slice from the persistent implementation plan. Repeat the same command to continue the roadmap. To focus on a phase or module, pass an argument:

```text
/build-peopleflow                         # Preflight, then next unblocked slice
/build-peopleflow MVP                     # Prioritize the MVP roadmap
/build-peopleflow Implement the Attendance Import vertical slice
/build-peopleflow Review and fix tenant isolation and audit integrity
```

## Three subagents

| Agent | Responsibility | Owned area |
|---|---|---|
| `peopleflow-platform` | Aspire, Clean Architecture, API, database, domain/application/infrastructure, import/attendance services, audit backend | Backend/platform |
| `peopleflow-experience` | Blazor HR/manager web UI and employee-only MAUI ESS, themes, animations, RTL/LTR, accessibility | Client applications |
| `peopleflow-quality` | Test strategy, automated tests, security/tenant/audit/import/attendance verification, regression reporting | `tests/**` and `Documentation/Implementation/**` |

The primary `peopleflow-orchestrator` coordinates exactly these three agents. It can call them again in additional rounds; they do not create additional subagents.

## Important operating behavior

- The command is an implementation workflow, not a guarantee that a large enterprise app will be completed in a single model turn. OpenCode may need multiple tool rounds and user approval for certain shell commands.
- The orchestrator must inspect existing work, preserve changes, coordinate ownership, build/test, and reassign defects for repair.
- Specialist edit permissions are path-scoped: platform owns backend/platform paths, experience owns Web/Mobile paths, and quality owns tests plus implementation documentation. The orchestrator integrates across boundaries.
- The default command is intentionally phase-bounded and resumable. Repeat `/build-peopleflow` to continue from the saved plan; it does not try to generate every module and page in one unbounded invocation.
- It has a bounded repair policy: up to four focused rounds per failing quality gate. If the environment lacks a .NET workload, SQL Server, Docker, provider, or credential, it records the blocker and continues independent work.
- It will not push to GitHub, deploy, delete/reset databases, apply migrations to a shared/production database, or use secret values.
- No system can guarantee correctness merely by spawning agents. Review the final diff and test evidence before accepting or deploying the product.

## Current OpenCode format

The kit uses project-local Markdown agents in `.opencode/agents/`, a Markdown command in `.opencode/commands/`, and `SKILL.md` directories in `.opencode/skills/`. These are the current documented locations and formats. See:

- https://opencode.ai/docs/agents
- https://opencode.ai/docs/commands
- https://opencode.ai/docs/skills
- https://opencode.ai/docs/permissions
