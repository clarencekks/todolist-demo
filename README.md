# Todolist Demo

This repository is currently in the design stage. It contains the Spec Kit workflow, the
[project constitution](.specify/memory/constitution.md), the
[feature specification](specs/001-build-todo-app/spec.md), and its
[implementation plan](specs/001-build-todo-app/plan.md). Application code and a database have
not been added yet; the plan's quickstart describes how to validate them after implementation.

## Project rules

The constitution is the source of truth for this project. It currently requires ASP.NET Core 10,
Entity Framework Core with Code First migrations, OpenAPI/Swagger documentation, JWT role-based
authentication, HTTPS, bcrypt password hashing, structured logging through `ILogger`, audit-log
retention, a 500 ms API response target, shared page layout, and test-driven development (TDD).
Read it before defining or implementing a feature.

## Commands used so far

These are **Codex/Spec Kit skill commands entered in the chat**, not PowerShell commands. Run them
from a Codex session opened in this repository.

| Step | Command entered | Why it was needed | Result |
| --- | --- | --- | --- |
| 1 | `$speckit-constitution` | Start the constitution workflow and inspect the active template and existing project rules. | The repository had only a blank constitution template. |
| 2 | `$speckit-constitution` with the technical, security, performance, coding, and governance requirements | Turn the supplied project standards into binding, reviewable rules before feature planning. | Created constitution v1.0.0. |
| 3 | `$speckit-constitution 幫我加入TDD的條件規格` | Make the existing TDD rule measurable: define the red/green/refactor sequence, required tests, and review evidence. | Expanded the constitution to v1.1.0. |
| 4 | `$speckit-specify 我要做一個todolist的應用程式` | Turn the app idea into user journeys, testable requirements, and success criteria. | Created `specs/001-build-todo-app/spec.md` and its quality checklist. |
| 5 | `$speckit-plan` | Choose the architecture, data model, interfaces, and validation approach under the constitution. | Created the plan, research, model, contracts, and quickstart in `specs/001-build-todo-app/`. |

The second command supplied these requirements: ASP.NET Core 10; EF Core Code First; OpenAPI;
JWT with roles and a 60-minute lifetime; Bearer authentication; bcrypt and HTTPS; a 500 ms API
target; shared layout; Microsoft C# conventions; business logic in PageModel or Service; TDD;
90-day audit logs; and environment-specific `ILogger` providers and log levels. The full wording
is preserved in the constitution.

### What the constitution command does

1. Resolves the active constitution template from `.specify`.
2. Reads the existing constitution and the requirements supplied in the chat.
3. Updates only `.specify/memory/constitution.md`, including its version and amendment report.
4. Checks the result for missing placeholders, valid dates, and testable rules.

Use `$speckit-constitution` again when project-wide rules change. A feature request belongs in a
feature specification instead of the constitution.

## Suggested next steps

The specification and plan commands above are complete for this feature. Enter the following
commands in the Codex chat when continuing the same feature.

| Order | Command | Why use it |
| --- | --- | --- |
| 1 | `$speckit-clarify` (if needed) | Resolve any new requirement questions before task generation. |
| 2 | `$speckit-tasks` | Break the plan into ordered, actionable tasks. |
| 3 | `$speckit-analyze` (optional) | Check the specification, plan, and tasks for gaps or conflicts. |
| 4 | `$speckit-implement` | Build the tasks, including the constitution's TDD checks. |

The plan resolves the initial-token question by using a non-API sign-in page while requiring
Bearer authentication on every API route. See the plan's
[research decisions](specs/001-build-todo-app/research.md) for the rationale and limitations.
