# System Architecture and Technology Stack

This document describes the implementation in the repository as inspected on 2026-11-29. Mermaid diagrams are embedded as Markdown source. GitHub and other Mermaid-enabled Markdown viewers render them; this workspace does not expose a dedicated Mermaid MCP plugin.

## System Diagram

```mermaid
flowchart LR
    Member[Member]
    Admin[Administrator]
    Browser[Web browser<br/>Razor-rendered HTML and CSS]
    ApiClient[API client]
    Operator[Deployment operator]
    App[ASP.NET Core 10 Todolist.Web]
    Db[(SQLite database)]
    Insights[Application Insights<br/>Production]

    Member --> Browser
    Admin --> Browser
    Browser -->|Razor Pages<br/>HttpOnly TodoAuth cookie| App
    ApiClient -->|JSON over HTTPS<br/>Authorization: Bearer JWT| App
    Operator -->|Interactive --seed-admin| App
    App -->|EF Core migrations and queries| Db
    App -->|ILogger telemetry in Production| Insights

    subgraph WebApp[Application boundary]
        App
        Pages[Razor Pages<br/>home, account, tasks, admin]
        Endpoints[Minimal API<br/>tasks and admin summary]
        Policies[JWT authentication<br/>MemberOnly / AdminOnly]
        Services[Application services]
        Model[Domain model<br/>User, TodoItem, AuditEvent]
        Persistence[AppDbContext and EF Core SQLite]
        Logs[ILogger<br/>Console in Development]
        Docs[OpenAPI<br/>Swagger UI in Development]
        App --> Pages
        App --> Endpoints
        App --> Policies
        Pages --> Services
        Endpoints --> Policies
        Policies --> Services
        Services --> Model
        Services --> Persistence
        Persistence --> Db
        App --> Logs
        App --> Docs
    end
```

**Trust boundaries:** Razor Pages read the JWT from the `TodoAuth` cookie; `/api` endpoints require a Bearer token in the `Authorization` header. Member task queries are scoped by the authenticated subject. Administrator routes expose aggregate counts only. Production enables HTTPS redirection, HSTS, and Application Insights; Development uses Console logging and exposes Swagger UI.

## Component Design

```mermaid
flowchart TB
    subgraph Presentation[Presentation]
        Layout[Shared Razor layout]
        AccountPages[Account Pages<br/>Register / Login / Logout]
        TaskPages[Task Pages<br/>List / Edit]
        AdminPage[Admin summary Page]
        TaskApi[Task endpoints<br/>/api/tasks]
        AdminApi[Admin endpoint<br/>/api/admin/summary]
        Static[Static files<br/>site.css / favicon.svg]
    end

    subgraph CrossCutting[Cross-cutting services]
        Authentication[JWT bearer handler<br/>cookie for web routes]
        Authorization[MemberOnly and AdminOnly policies]
        Tokens[JwtTokenService<br/>60-minute JWT]
        Clock[IClock]
        Logging[ILogger]
        OpenApi[OpenAPI document<br/>Swagger UI in Development]
    end

    subgraph Application[Application services]
        Accounts[AccountService<br/>register / authenticate]
        Todos[TodoService<br/>validate / query / mutate]
        Summary[AdminSummaryService<br/>aggregate counts]
    end

    subgraph Core[Domain]
        User[User and UserRole]
        Todo[TodoItem and TodoStatus]
        Audit[AuditEvent]
    end

    subgraph Persistence[Persistence]
        Context[AppDbContext]
        Ef[EF Core SQLite provider<br/>Code First migrations]
        Database[(SQLite)]
    end

    AccountPages --> Layout
    TaskPages --> Layout
    AdminPage --> Layout
    AccountPages --> Accounts
    AccountPages --> Tokens
    TaskPages --> Todos
    TaskApi --> Authentication
    AdminApi --> Authentication
    Authentication --> Authorization
    TaskApi --> Authorization
    AdminApi --> Authorization
    TaskApi --> Todos
    AdminApi --> Summary
    Accounts --> User
    Todos --> Todo
    Todos --> Audit
    Accounts --> Context
    Todos --> Context
    Summary --> Context
    Accounts --> Clock
    Todos --> Clock
    Tokens --> Clock
    Accounts --> Logging
    Todos --> Logging
    Context --> Ef
    Ef --> Database
    Presentation --> Static
    TaskApi --> OpenApi
    AdminApi --> OpenApi
```

### Component responsibilities

| Component | Responsibility |
| --- | --- |
| Razor Pages | Render the browser UI and handle form submissions with server-side validation. |
| Minimal API endpoints | Provide JSON task operations and an administrator summary under `/api`. |
| Authentication and authorization | Validate JWT issuer, audience, signature, and lifetime; enforce member/admin role policies. |
| AccountService | Validate email, reject duplicate accounts, hash passwords with BCrypt, and authenticate users. |
| TodoService | Enforce title rules and owner scoping; perform task reads and mutations; serialize SQLite writes in-process. |
| AdminSummaryService | Return member, pending-task, and completed-task counts without task details. |
| Domain | Define users, roles, tasks, task status, audit actions, and the clock abstraction. |
| AppDbContext | Map domain entities and indexes; apply Code First migrations through EF Core. |
| AuditEvent | Persist status-change and delete events in the same transaction as the corresponding task mutation. |
| OpenAPI | Describe protected API routes; Swagger UI is registered for Development. |

## Activity Diagram: Member Task Management

```mermaid
flowchart TD
    Start([Start]) --> Open[Open task workspace or call task API]
    Open --> HasJwt{Valid JWT?}
    HasJwt -- No --> Login[Sign in or register]
    Login --> Credentials{Credentials and input valid?}
    Credentials -- No --> AuthError[Show validation or sign-in error]
    AuthError --> Login
    Credentials -- Yes --> Issue[Issue 60-minute JWT]
    Issue --> RoleCheck
    HasJwt -- Yes --> RoleCheck{Member role?}
    RoleCheck -- No --> Denied[Return access denied]
    RoleCheck -- Yes --> Choose[Choose create, edit, status change, or delete]

    Choose --> Operation{Operation}
    Operation -- Create --> CreateInput[Enter title, notes, due date]
    CreateInput --> Validate{Title is 1-200 characters?}
    Validate -- No --> InputError[Show validation error]
    InputError --> CreateInput
    Validate -- Yes --> Create[Create task with owner from JWT subject]
    Create --> Save[Save through EF Core to SQLite]

    Operation -- Edit --> LoadOwned[Load task by ID and owner ID]
    Operation -- Complete / reopen --> LoadOwned
    Operation -- Delete --> LoadOwned
    LoadOwned --> Exists{Owned task found?}
    Exists -- No --> NotFound[Return not found]
    Exists -- Yes --> Mutate{Operation}
    Mutate -- Edit --> EditInput[Validate and update editable fields]
    EditInput --> Save
    Mutate -- Complete / reopen --> Change[Change status]
    Change --> AuditStatus[Write status audit event]
    AuditStatus --> CommitStatus[Save task and audit in one transaction]
    Mutate -- Delete --> Remove[Delete task]
    Remove --> AuditDelete[Write delete audit event]
    AuditDelete --> CommitDelete[Save delete and audit in one transaction]
    CommitStatus --> Success([Show updated task list])
    CommitDelete --> Success
    Save --> Success
    NotFound --> End([End])
    Denied --> End
    Success --> End
```

## Application Technology Stack and Libraries

Versions below are the versions/ranges declared in project files. Wildcard versions are floating declarations; they are not claims about the precise package versions restored on a particular machine.

| Area | Technology or library | Declared version | Use |
| --- | --- | --- | --- |
| Runtime and language | .NET / ASP.NET Core / C# | `net10.0` | Hosts the Razor Pages application and Minimal API. |
| Browser UI | Razor Pages, HTML, CSS | ASP.NET Core 10; no UI package | Server-rendered home, account, task, and admin pages with shared layout. |
| API | ASP.NET Core Minimal APIs | ASP.NET Core 10 | JSON task and administrator-summary endpoints. |
| Persistence | `Microsoft.EntityFrameworkCore.Sqlite` | `10.0.*` | EF Core provider for the SQLite database. |
| Migrations | `Microsoft.EntityFrameworkCore.Design` | `10.0.*` (`PrivateAssets=all`) | Design-time support for Code First migrations. |
| EF CLI | `dotnet-ef` local tool | `10.0.15` | Create and apply database migrations. |
| Authentication | `Microsoft.AspNetCore.Authentication.JwtBearer` | `10.0.*` | JWT validation for API Bearer tokens and the web auth cookie. |
| JWT primitives | `System.IdentityModel.Tokens.Jwt`, `Microsoft.IdentityModel.Tokens` | Transitive via JWT authentication dependency | Create and validate JWTs; not directly version-pinned in the web project. |
| OpenAPI | `Microsoft.AspNetCore.OpenApi` | `10.0.*` | Generate the OpenAPI description for API endpoints. |
| API documentation UI | `Swashbuckle.AspNetCore.SwaggerUI` | `10.*` | Swagger UI, enabled in Development. |
| Password hashing | `BCrypt.Net-Next` | `4.2.0` | Hash and verify account passwords. |
| Production telemetry | `Microsoft.ApplicationInsights.AspNetCore` | `2.*` | Production `ILogger` telemetry and Application Insights integration. |
| Logging | `Microsoft.Extensions.Logging` / `ILogger` | ASP.NET Core 10 shared framework | Console provider in Development; Application Insights provider in Production. |
| Test framework | `xunit` | `2.9.3` | Unit and integration tests. |
| Test runner | `xunit.runner.visualstudio` | `3.1.4` | Discovers and runs xUnit tests with `dotnet test`. |
| Test platform | `Microsoft.NET.Test.Sdk` | `17.14.1` | .NET test host. |
| Coverage | `coverlet.collector` | `6.0.4` | Collect test coverage. |
| ASP.NET integration testing | `Microsoft.AspNetCore.Mvc.Testing` | `10.0.*` | Host the application in integration tests. |
| Browser E2E | Playwright MCP | External Codex MCP tool; not a project package | Runs documented browser scenarios and captures evidence. |
| Performance validation | In-repository C# harness and PowerShell script | Project targets `net10.0` | Exercises API load profiles; not a third-party UI/runtime library. |

The web application has no DevExtreme, JavaScript UI framework, or frontend package manager dependency. `site.css` and Razor markup implement the interface.

## Solution Projects

| Project | Role |
| --- | --- |
| `src/Todolist.Web` | Web UI, API, domain/application code, persistence, migrations, and security. |
| `tests/Todolist.UnitTests` | Isolated service and model tests. |
| `tests/Todolist.IntegrationTests` | HTTP, persistence, authorization, and cross-cutting integration tests. |
| `tests/Todolist.Performance` | Performance harness referencing the integration-test support project. |

## Related Documentation

- [OpenAPI contract](../specs/001-build-todo-app/contracts/openapi.yaml)
- [Operations and deployment guidance](../src/Todolist.Web/OPERATIONS.md)
- [Project constitution](../.specify/memory/constitution.md)
- [Gallery-inspired UI quickstart](../specs/002-gallery-inspired-ui/quickstart.md)
