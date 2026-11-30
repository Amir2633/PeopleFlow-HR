# Build Kit Manifest

- One command: `.opencode/commands/build-peopleflow.md` (`/build-peopleflow`)
- Primary orchestrator: `.opencode/agents/peopleflow-orchestrator.md`
- Specialist subagents: `peopleflow-platform`, `peopleflow-experience`, `peopleflow-quality`
- Project rules: `AGENTS.md`
- Project documentation: 4 Markdown files in `Documentation/`
- Project skills: 12 `SKILL.md` files in `.opencode/skills/`

- Pre-build decision gate template: `Documentation/Implementation/00_PRE_BUILD_GATE.md`
- Specialist edit permissions are path-scoped.
- `/build-peopleflow` is resumable and implements one verified vertical slice per invocation by default.
