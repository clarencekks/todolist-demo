# Todolist Demo

This repository contains an ASP.NET Core 10 todo app with Razor Pages, a Bearer JWT API,
and a SQLite database managed by Entity Framework Core migrations. Members manage their
own tasks. Administrators see aggregate counts only. The
[constitution](.specify/memory/constitution.md),
[specification](specs/001-build-todo-app/spec.md),
[plan](specs/001-build-todo-app/plan.md), and
[tasks](specs/001-build-todo-app/tasks.md) explain the design and validation rules.
The [system architecture, Mermaid diagrams, and technology stack](docs/architecture.md)
describe the running components and declared libraries.
The bilingual [development technical user manual](docs/development-user-manual.md)
explains the Spec Kit workflow, Codex skills, Playwright MCP, and E2E practices.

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
| 6 | `$speckit-tasks` | Turn the approved design into ordered, test-first work items grouped by user story. | Created `specs/001-build-todo-app/tasks.md`. |
| 7 | `$speckit-implement` | Implement the tasks in red/green/refactor order and record verification. | Created the app, migrations, tests, load harness, and this setup guide. |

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

## Gallery-inspired UI feature

The visual refresh in `specs/002-gallery-inspired-ui/` takes its layout and visual cues from the
DevExpress ASP.NET UI Template Gallery. It uses the project's existing Razor Pages and CSS. It does
not install DevExtreme or add a UI framework, license, database change, or new application route.
The reason for this scope is to get the business-app look while keeping the current app behavior,
authentication, authorization, and deployment footprint.

### Spec Kit commands for this feature

These `$...` commands are entered in Codex chat from this repository; they are not PowerShell
commands. Each skill reads the existing feature artifacts and writes the artifact listed below.

| Order | Command | What it does | Why/when to use it | Feature output |
| --- | --- | --- | --- | --- |
| 1 | `$speckit-specify` | Writes user stories, requirements, and success criteria from the request. | Agree on what the UI should look and behave like before designing it. | `specs/002-gallery-inspired-ui/spec.md` and checklist |
| 2 | `$speckit-plan` | Records technical approach, research, UI contract, and validation quickstart. | Resolve how the requested design fits the existing architecture and constraints. | `plan.md`, `research.md`, `data-model.md`, `contracts/ui-contract.md`, `quickstart.md` |
| 3 | `$speckit-tasks` | Breaks the plan into ordered implementation and validation tasks. | Make the work reviewable and keep acceptance coverage ahead of view changes. | `specs/002-gallery-inspired-ui/tasks.md` |
| 4 | `$speckit-implement` | Executes the tasks, updates task status, and records validation evidence. | Build the feature against the approved plan and verify the result. | Existing Razor/CSS, E2E cases, screenshots, and task completion status |
| 5 | `$speckit-analyze` | Checks consistency across specification, plan, and tasks. | Review the generated artifacts for conflicts or missing requirements. | Analysis report; it does not change application behavior |
| 6 | `$speckit-implement` (after analysis fixes) | Implements any agreed missing tasks. | Close gaps found by analysis before considering the feature finished. | Updated application and task record |

Use `$e2e-testing` after browser-visible changes to execute the scenarios in
`specs/001-build-todo-app/e2e-testing.md` with the configured Playwright MCP and save screenshots.
This is a Codex skill that drives a browser; it is not a `dotnet` or `npm` shell command. The
feature-specific quickstart is `specs/002-gallery-inspired-ui/quickstart.md`.

### UI pages and user functions

| Route | Function | Why the page is included in the shared design |
| --- | --- | --- |
| `/` | Introduces the app and points visitors to registration. | Gives new visitors a clear starting action. |
| `/Account/Login` | Signs in an existing account and shows validation or expired-session feedback. | Keeps a clear account entry point and makes errors visible. |
| `/Account/Register` | Creates a member account. | Provides the same form hierarchy and visual feedback as sign-in. |
| `/Account/Logout` | Asks the signed-in user to confirm sign-out. | Makes the session-ending action explicit. |
| `/Tasks` | Creates, filters, completes, restores, edits, and deletes the current member's tasks. | Groups task controls and status so the main work is easy to scan on desktop and mobile. |
| `/Tasks/Edit/{id}` | Changes a task's title, notes, and due date. | Provides a focused form with clear save and cancel actions. |
| `/Admin/Summary` | Shows member, pending-task, and completed-task aggregate counts to administrators. | Gives administrators a compact summary without exposing task details. |

Every route uses the shared top toolbar, role-aware navigation, content landmark, page hierarchy,
focus styling, and responsive layout. At 375 px the navigation and task rows reflow; at 1280 px the
application uses the wider business-app frame. Keyboard focus is visible, form labels remain
associated with fields, and existing server-side validation and access rules remain authoritative.
When an expired JWT redirects to sign-in, the `expired=true` query flag displays the existing
session-expired notice; the token lifetime and no-renewal behavior are unchanged.

### Build and browser verification for the UI feature

From the repository root, restore dependencies once if necessary and build the web project:

```powershell
$dotnet = if (Test-Path '.tools/dotnet/dotnet.exe') { '.tools/dotnet/dotnet.exe' } else { 'dotnet' }
& $dotnet restore Todolist.slnx
& $dotnet build src/Todolist.Web/Todolist.Web.csproj --no-restore
```

`restore` downloads project dependencies; `build` compiles Razor views and CSS-backed app assets,
so it catches Razor syntax and C# compilation errors without changing the database. If a local web
process is already using the normal `bin/Debug` output, stop that specific process before building,
or build to a separate output directory to avoid replacing a loaded DLL:

```powershell
& $dotnet build src/Todolist.Web/Todolist.Web.csproj --no-restore -p:UseAppHost=false -p:OutputPath='../../artifacts/build/'
```

Use the `Development (HTTP)` launch profile from the local setup section for ordinary local UI
work. For an isolated manual run, set the development database and an ephemeral signing key in the
current PowerShell session, then start the built app on an unused localhost port:

```powershell
$keyBytes = New-Object byte[] 32
[Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($keyBytes)
$env:Jwt__SigningKey = [Convert]::ToBase64String($keyBytes)
$databasePath = Join-Path (Get-Location) 'src/Todolist.Web/todolist.development.db'
$env:ConnectionStrings__TodoDb = "Data Source=$databasePath"
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:ASPNETCORE_URLS = 'http://localhost:5288'
& $dotnet artifacts/build/Todolist.Web.dll
```

The random key is process-local and should not be committed. The database path selects the local
development SQLite file. The HTTP URL supports local browser work without HTTPS; do not use this
configuration for deployment. Choose a free port if `5288` is already occupied. Stop a foreground
server with `Ctrl+C`; for a hidden `Start-Process` server, stop only the PID printed when that
specific server was launched.

Then open `http://localhost:5288`, register a synthetic member, and use the browser MCP tools in
Codex to inspect the routes at 1280 px and 375 px. Use the accessible labels to drive forms, test
empty/validation/list/edit/filter/complete/restore/delete states, verify administrator-only access,
and save screenshots by case ID under `artifacts/e2e/002-gallery-inspired-ui/<run-id>/`. Never put
real account credentials, JWTs, or private task text in screenshots or reports. If session expiry
cannot be controlled, record TC-009 as blocked; do not substitute a non-expired session.

## Local setup

Run these PowerShell commands from the repository root after installing the
.NET 10 SDK. This workspace also has a local SDK under ignored `.tools/`.
Keep the signing key outside Git. For local HTTP development, use the
`Development (HTTP)` profile; production continues to require HTTPS.

```powershell
$dotnet = if (Test-Path '.tools/dotnet/dotnet.exe') { '.tools/dotnet/dotnet.exe' } else { 'dotnet' }
& $dotnet --version
& $dotnet tool restore
& $dotnet restore Todolist.slnx
$keyBytes = New-Object byte[] 32
[Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($keyBytes)
$key = [Convert]::ToBase64String($keyBytes)
$env:Jwt__SigningKey = $key
$databasePath = Join-Path (Get-Location) 'src/Todolist.Web/todolist.development.db'
$env:ConnectionStrings__TodoDb = "Data Source=$databasePath"
& $dotnet ef database update --project src/Todolist.Web --startup-project src/Todolist.Web
$env:ASPNETCORE_ENVIRONMENT = 'Development'
& $dotnet run --project src/Todolist.Web --launch-profile 'Development (HTTP)'
```

| Command | Why it is needed |
| --- | --- |
| `--version` | Confirm that the SDK is .NET 10 before restoring or building. |
| `tool restore` | Install the repository's pinned `dotnet-ef` migration tool. |
| `restore Todolist.slnx` | Download the app and test project dependencies. |
| `Jwt__SigningKey` | Supply a base64-encoded random 32-byte JWT signing key to this shell only. |
| `ConnectionStrings__TodoDb` | Point EF migrations at the same development SQLite file used by the app. |
| `ef database update` | Apply Code First migrations to `todolist.development.db`. |
| `run ... --launch-profile 'Development (HTTP)'` | Serve the app at `http://localhost:5263` without a development certificate. |

Register members at `http://localhost:5263/Account/Register` and sign in at
`/Account/Login`. Member tasks are at `/Tasks`; the admin overview is at
`/Admin/Summary`. The sign-in page issues a 60-minute JWT in a secure HttpOnly
cookie over HTTPS and an HttpOnly cookie over local HTTP. API callers must send that JWT as a Bearer token in the
`Authorization` header. There is no automatic renewal. Open Swagger UI at
`http://localhost:5263/swagger` in Development; the protected OpenAPI JSON is
at `/api/openapi/v1.json`. The API contract is in
[openapi.yaml](specs/001-build-todo-app/contracts/openapi.yaml).

## Validation commands

```powershell
& $dotnet format Todolist.slnx --verify-no-changes --no-restore
& $dotnet test Todolist.slnx --no-restore
& 'tests/performance/task-api-load.ps1' -Minutes 10 -WarmupSeconds 30
```

`format` checks C# style, `test` runs unit and SQLite-backed integration tests,
and the load script seeds 100 accounts with 500 tasks each, then exercises 20
concurrent virtual users for 10 minutes after warm-up. Test results and any
limits are recorded in [verification.md](specs/001-build-todo-app/verification.md).
Follow the [quickstart](specs/001-build-todo-app/quickstart.md) for browser
scenarios. Production configuration, backup, and 90-day log retention are in
[OPERATIONS.md](src/Todolist.Web/OPERATIONS.md).
