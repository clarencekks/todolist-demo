---
description: "Task list for the Todolist Demo feature"
---

# Tasks: 待辦清單應用程式

**Input**: Design documents from `specs/001-build-todo-app/`

**Prerequisites**: [plan.md](plan.md), [spec.md](spec.md), [research.md](research.md),
[data-model.md](data-model.md), [contracts/](contracts/), [quickstart.md](quickstart.md),
[constitution.md](../../.specify/memory/constitution.md)

**Tests**: Required by constitution v1.1.0. For each behavior, write and run a test that
fails because the behavior is absent before changing production behavior; compilation or
test-setup errors do not count as the red phase. Keep red, green, and post-refactor evidence.

**Organization**: Tasks are grouped by user story and ordered for incremental delivery.
All paths below are relative to the repository root.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel after its stated prerequisites; it touches different files.
- **[Story]**: Required for tasks inside a user story phase.

## Path Conventions

- Web application: `src/Todolist.Web/`
- Unit and integration tests: `tests/Todolist.UnitTests/` and `tests/Todolist.IntegrationTests/`
- Feature evidence: `specs/001-build-todo-app/`

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Create a compilable .NET 10 solution and test projects. The local environment
currently lacks `dotnet`; install the .NET 10 SDK before executing these tasks.

- [X] T001 Create `Todolist.slnx`, `src/Todolist.Web/Todolist.Web.csproj`, minimal `src/Todolist.Web/Program.cs`, `tests/Todolist.UnitTests/Todolist.UnitTests.csproj`, and `tests/Todolist.IntegrationTests/Todolist.IntegrationTests.csproj`; add both test projects to the solution.
- [X] T002 Add the plan's EF Core 10 SQLite, JWT Bearer, OpenAPI, Swagger UI, bcrypt, Application Insights, xUnit, and WebApplicationFactory dependencies to `src/Todolist.Web/Todolist.Web.csproj`, `tests/Todolist.UnitTests/Todolist.UnitTests.csproj`, and `tests/Todolist.IntegrationTests/Todolist.IntegrationTests.csproj`; restore and build `Todolist.slnx`.
- [X] T003 [P] Add Microsoft C# formatting and analyzer settings to `.editorconfig` and `Directory.Build.props`; verify `dotnet format Todolist.slnx --verify-no-changes` works.
- [X] T004 [P] Add a local `dotnet-ef` tool manifest at `.config/dotnet-tools.json` and ignore database files, secrets, and build outputs in `.gitignore`.

**Checkpoint**: A minimal application and both test projects build with no feature behavior.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Establish shared test seams, persistence, configuration, HTTPS, logging,
and common layout before implementing user journeys.

**CRITICAL**: Complete this phase before starting any user story.

- [X] T005 Create `tests/Todolist.IntegrationTests/Support/TodoWebApplicationFactory.cs` with isolated temporary SQLite databases, deterministic clock and JWT key overrides, and HTTP clients for page and API tests; create `tests/Todolist.UnitTests/Support/FixedClock.cs`.
- [X] T006 Create `src/Todolist.Web/Infrastructure/AppDbContext.cs` with EF Core SQLite registration and a design-time factory in `src/Todolist.Web/Infrastructure/AppDbContextFactory.cs`; leave entity mappings to the first relevant story.
- [X] T007 Define validated configuration for the 60-minute JWT, issuer, audience, signing key, and SQLite path in `src/Todolist.Web/Security/JwtOptions.cs`, `src/Todolist.Web/appsettings.json`, and `src/Todolist.Web/appsettings.Development.json`; keep real secrets out of source control.
- [X] T008 First add and run expected-red HTTPS, antiforgery, and provider-selection checks in `tests/Todolist.IntegrationTests/FoundationPolicyTests.cs`; then configure HTTPS enforcement, Razor Pages antiforgery, development Console logging, production Application Insights logging, and structured `ILogger` use in `src/Todolist.Web/Program.cs` and `src/Todolist.Web/appsettings.Production.json`, documenting 90-day provider retention in `src/Todolist.Web/OPERATIONS.md`.
- [X] T009 First add and run an expected-red shared-layout render check in `tests/Todolist.IntegrationTests/LayoutTests.cs`; then create navigation and empty/error display shell in `src/Todolist.Web/Pages/Shared/_Layout.cshtml` and `src/Todolist.Web/Pages/Shared/_ValidationSummary.cshtml`, keeping business rules out of cshtml.

**Checkpoint**: Test host, database connection, configuration, and shared page shell are ready.

---

## Phase 3: User Story 1 - 會員建立並查看個人待辦事項 (Priority: P1) 🎯 MVP

**Goal**: A visitor registers and signs in; a Member creates and later retrieves only
their own pending tasks.

**Independent Test**: Register two members, sign in, create a task for each, sign out
and back in, and verify each member sees only their own persisted task.

### Tests for User Story 1 — write and run red first

- [X] T010 [P] [US1] Add registration, duplicate-email, password validation, login/logout, expiry, and bcrypt-not-plaintext integration tests in `tests/Todolist.IntegrationTests/AccountFlowTests.cs`; run them and confirm expected behavior failures before account implementation.
- [X] T011 [P] [US1] Add Bearer-only, 401 challenge, create/list/get, invalid title, and cross-owner 404 contract tests for `contracts/openapi.yaml` in `tests/Todolist.IntegrationTests/TaskCreateContractTests.cs`; run them red before API implementation.
- [X] T012 [P] [US1] Add register-to-task, empty list, persistence after re-login, and member isolation page tests for `contracts/pages.md` in `tests/Todolist.IntegrationTests/MemberJourneyTests.cs`; run them red before PageModel implementation.
- [X] T013 [P] [US1] Add signed/expired/wrong-role JWT, cookie-only page access, header-only API access, and HTTPS tests in `tests/Todolist.IntegrationTests/AuthenticationBoundaryTests.cs`; run them red before authentication wiring.

### Implementation for User Story 1

- [X] T014 [P] [US1] Implement and map `src/Todolist.Web/Domain/User.cs` using every canonical field rule in `data-model.md`: `User.Id`, `User.Email`, `User.NormalizedEmail`, `User.PasswordHash`, `User.Role`, `User.CreatedAtUtc`; never serialize or log the password hash.
- [X] T015 [P] [US1] Implement `src/Todolist.Web/Domain/TodoItem.cs` using every canonical field rule in `data-model.md`: `TodoItem.Id`, `TodoItem.OwnerUserId`, `TodoItem.Title`, `TodoItem.Notes`, `TodoItem.DueDate`, `TodoItem.Status`, `TodoItem.CreatedAtUtc`, `TodoItem.UpdatedAtUtc`.
- [X] T016 [US1] Map User and TodoItem, the normalized-email unique index, and owner/list indexes in `src/Todolist.Web/Infrastructure/AppDbContext.cs` according to `data-model.md`; run focused validation tests green as mappings are added.
- [X] T017 [US1] Generate and review the `InitialCreate` Code First migration in `src/Todolist.Web/Infrastructure/Migrations/`; verify `dotnet ef database update` creates the schema and rerun the SQLite integration tests.
- [X] T018 [P] [US1] Implement registration and credential validation with case-insensitive email uniqueness and bcrypt in `src/Todolist.Web/Application/Services/AccountService.cs`; make T010 account tests pass.
- [X] T019 [P] [US1] Implement a 60-minute JWT with subject, role, issuer, audience, signature, and no refresh path in `src/Todolist.Web/Security/JwtTokenService.cs`; make T013 token tests pass.
- [X] T020 [US1] Wire one JWT validation policy for protected Pages and Bearer-only `/api` requests in `src/Todolist.Web/Security/JwtAuthenticationExtensions.cs` and `src/Todolist.Web/Program.cs`; return 401 plus `WWW-Authenticate` for missing/invalid/wrong-role API credentials.
- [X] T021 [US1] Implement non-API register, login, and logout forms with secure HttpOnly JWT cookie and antiforgery in `src/Todolist.Web/Pages/Account/Register.cshtml.cs`, `Register.cshtml`, `Login.cshtml.cs`, `Login.cshtml`, and `Logout.cshtml.cs`; make T010/T012 page flow tests pass.
- [X] T022 [US1] Implement owner-filtered create, pending/all list, and get behavior with trimmed-title validation and UTC timestamps in `src/Todolist.Web/Application/Services/TodoService.cs`; cover Service behavior with `tests/Todolist.UnitTests/TodoServiceCreateTests.cs` before adding each behavior.
- [X] T023 [P] [US1] Map `GET /api/tasks`, `POST /api/tasks`, and `GET /api/tasks/{id}` with the contract's response shapes in `src/Todolist.Web/Api/TaskEndpoints.cs`; make T011 tests green without accepting auth cookies as API credentials.
- [X] T024 [P] [US1] Implement member-only create/list and empty-state PageModel behavior in `src/Todolist.Web/Pages/Tasks/Index.cshtml.cs` and presentation in `Index.cshtml`; make T012 member journey tests green.
- [X] T025 [US1] First add and run an expected-red live-versus-contract test in `tests/Todolist.IntegrationTests/OpenApiContractTests.cs`; then configure generated OpenAPI, Bearer security scheme, and development Swagger UI in `src/Todolist.Web/Program.cs` and `src/Todolist.Web/Api/OpenApiConfiguration.cs` to match `specs/001-build-todo-app/contracts/openapi.yaml`.
- [X] T026 [US1] Run US1 unit/integration tests, refactor with green tests, and record red/green/post-refactor results plus the independent P1 walkthrough in `specs/001-build-todo-app/verification.md`.

**Checkpoint**: P1 is a usable private to-do MVP and passes its independent test.

---

## Phase 4: User Story 2 - 會員整理及完成待辦事項 (Priority: P2)

**Goal**: A Member edits, completes, reopens, filters, and deletes owned tasks;
sensitive changes create durable audit records.

**Independent Test**: Using existing member tasks, edit one, complete and filter it,
reopen it, delete it, and verify actor/time audit records and no effect on another member.

### Tests for User Story 2 — write and run red first

- [X] T027 [P] [US2] Add PUT/PATCH/DELETE contract tests for invalid input, owner isolation, status changes, and response shapes in `tests/Todolist.IntegrationTests/TaskMutationContractTests.cs`; run red before mutation endpoints.
- [X] T028 [P] [US2] Add edit, filter, complete/reopen, confirmation, missing task, and expired-session page tests in `tests/Todolist.IntegrationTests/TaskMutationPageTests.cs`; run red before page handlers.
- [X] T029 [P] [US2] Add Service and SQLite transaction tests for edit timestamps, status audit, delete audit, and retained audit after deletion in `tests/Todolist.IntegrationTests/TaskAuditTests.cs`; run red before mutation logic.

### Implementation for User Story 2

- [X] T030 [US2] Implement `src/Todolist.Web/Domain/AuditEvent.cs` using every canonical field rule in `data-model.md`: `AuditEvent.Id`, `AuditEvent.ActorUserId`, `AuditEvent.TargetTodoId`, `AuditEvent.Action`, `AuditEvent.OccurredAtUtc`, `AuditEvent.OldStatus`, `AuditEvent.NewStatus`.
- [X] T031 [US2] Add AuditEvent mapping without cascading task deletion in `src/Todolist.Web/Infrastructure/AppDbContext.cs` and generate/review the `AddAuditEvents` migration in `src/Todolist.Web/Infrastructure/Migrations/`; make database tests green.
- [X] T032 [US2] Implement owner-filtered edit, pending/completed/all filter, complete, reopen, and delete with atomic TodoItem/AuditEvent transactions and structured `ILogger` events in `src/Todolist.Web/Application/Services/TodoService.cs`; make T029 tests green without logging task contents or credentials.
- [X] T033 [P] [US2] Map `PUT /api/tasks/{id}`, `PATCH /api/tasks/{id}/status`, and `DELETE /api/tasks/{id}` in `src/Todolist.Web/Api/TaskEndpoints.cs`; make T027 contract tests green and preserve 401/404 semantics.
- [X] T034 [P] [US2] Add filter, complete/reopen, and confirm-delete handlers in `src/Todolist.Web/Pages/Tasks/Index.cshtml.cs`, plus edit flow in `src/Todolist.Web/Pages/Tasks/Edit.cshtml.cs` and `Edit.cshtml`; make T028 tests green while keeping business logic in Service.
- [X] T035 [US2] Update `src/Todolist.Web/Pages/Tasks/Index.cshtml` to show status filters, edit links, confirmation, and clear empty/error states; verify shared layout and no unsaved change is shown as saved.
- [X] T036 [US2] Run US2 tests, refactor with green tests, and append red/green/post-refactor results plus the independent P2 walkthrough to `specs/001-build-todo-app/verification.md`.

**Checkpoint**: P2 independently proves task lifecycle, ownership, and audit behavior.

---

## Phase 5: User Story 3 - 管理員查看使用概況 (Priority: P3)

**Goal**: An operator-created Admin sees member/pending/completed totals only;
a Member sees no admin data or task contents.

**Independent Test**: Seed one Admin and two Members with known tasks, verify
aggregate counts and zero task content exposure, then verify Member denial.

### Tests for User Story 3 — write and run red first

- [X] T037 [P] [US3] Add admin summary API count, member-role 401, missing-token 401, and no-content contract tests in `tests/Todolist.IntegrationTests/AdminSummaryContractTests.cs`; run red before endpoint work.
- [X] T038 [P] [US3] Add Admin page count and Member-denial tests in `tests/Todolist.IntegrationTests/AdminSummaryPageTests.cs`; run red before PageModel work.
- [X] T039 [P] [US3] Add operator bootstrap tests for Admin role, duplicate admin, hidden password, and absence of public admin registration in `tests/Todolist.IntegrationTests/AdminBootstrapTests.cs`; run red before bootstrap implementation.

### Implementation for User Story 3

- [X] T040 [US3] Implement aggregate member and task-status counts without loading titles/notes in `src/Todolist.Web/Application/Services/AdminSummaryService.cs`; cover count rules with `tests/Todolist.UnitTests/AdminSummaryServiceTests.cs` before completing behavior.
- [X] T041 [P] [US3] Map `GET /api/admin/summary` with admin-only role policy and the contract's count-only response in `src/Todolist.Web/Api/AdminEndpoints.cs`; make T037 tests green.
- [X] T042 [P] [US3] Implement admin-only summary PageModel in `src/Todolist.Web/Pages/Admin/Summary.cshtml.cs` and count-only view in `Summary.cshtml`; make T038 tests green.
- [X] T043 [US3] Add operator-only `--seed-admin` CLI mode that prompts for email and hidden password, hashes with bcrypt, and uses no public route in `src/Todolist.Web/Infrastructure/AdminBootstrap.cs` and `src/Todolist.Web/Program.cs`; make T039 tests green.
- [X] T044 [US3] Run US3 tests, refactor with green tests, and append red/green/post-refactor results plus the independent P3 walkthrough to `specs/001-build-todo-app/verification.md`.

**Checkpoint**: All three user stories pass independently; Admin sees aggregate data only.

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: Verify requirements that span all stories and prepare a reviewable release.

- [X] T045 Add failing integration checks for HTTPS-only access, 401 behavior on every API route, OpenAPI parity, and no secret/task-note values in structured logs in `tests/Todolist.IntegrationTests/CrossCuttingPolicyTests.cs`; run red for any missing behavior before fixes.
- [X] T046 Fix cross-cutting security, documentation, and logging failures in `src/Todolist.Web/Program.cs`, `src/Todolist.Web/Api/OpenApiConfiguration.cs`, and `src/Todolist.Web/appsettings.Production.json`; verify Application Insights and audit retention configuration in `src/Todolist.Web/OPERATIONS.md`.
- [X] T047 Create a reproducible 20-user, 100-account, 500-tasks-per-account Release load scenario in `tests/performance/task-api-load.ps1`; record setup and expected metrics in `specs/001-build-todo-app/verification.md`.
- [X] T048 Run the 10-minute warmed load scenario, record maximum time for each API operation and user-visible 2-second results in `specs/001-build-todo-app/verification.md`; if any limit fails, optimize `src/Todolist.Web/Application/Services/TodoService.cs` or its indexes and rerun.
- [X] T049 Run `dotnet format Todolist.slnx --verify-no-changes`, `dotnet test`, and every scenario in `specs/001-build-todo-app/quickstart.md`; record outputs, open issues, and constitution compliance in `specs/001-build-todo-app/verification.md`.
- [X] T050 Update project setup, local run, API documentation, and validation commands in `README.md` based on the working application and `src/Todolist.Web/OPERATIONS.md`.

**Checkpoint**: The feature passes the constitution and quickstart gates, with recorded evidence.

---

## Dependencies & Execution Order

### Phase Dependencies

- Phase 1 Setup → Phase 2 Foundational → Phase 3 US1.
- US2 and US3 both depend on US1's User/TodoItem schema, authentication, and shared services.
  After US1, US2 and US3 can proceed in parallel in separate files where marked [P].
- Phase 6 follows all desired user stories; T045 tests precede T046 fixes,
  and T047 load harness precedes T048 measurement.

### User Story Dependencies

- **US1 (P1)**: Starts after foundation; has no story dependency and is the MVP.
- **US2 (P2)**: Uses US1's TodoItem and TodoService; independently tests lifecycle and audit.
- **US3 (P3)**: Uses US1's User/TodoItem and authentication; independently tests admin counts.
  It does not depend on US2's audit implementation.

### Within Each User Story

- Write and run story tests first; verify failure is due to absent target behavior.
- Add entity fields from `data-model.md`, then persistence mappings/migrations,
  Services, API/Page interfaces, and green-test validation.
- Rerun related tests after refactoring; record evidence in `verification.md`.

### Parallel Opportunities

- T003 and T004 edit independent setup files after the solution skeleton exists.
- T010–T013, T027–T029, and T037–T039 are separate test files and can be written
  concurrently after their respective prerequisites.
- T014 and T015 are separate model files; T018 and T019 are separate service/security files.
- T023/T024, T033/T034, and T041/T042 use separate API and Page files once shared
  Services are ready.
- US2 and US3 can be assigned to separate contributors after US1; shared
  `Program.cs` and `AppDbContext.cs` changes still require sequencing.

---

## Parallel Example: User Story 1

```text
After T009: T010 AccountFlowTests.cs, T011 TaskCreateContractTests.cs,
            T012 MemberJourneyTests.cs, T013 AuthenticationBoundaryTests.cs
After all four expected-red checks: T014 Domain/User.cs and T015 Domain/TodoItem.cs
After T022: T023 Api/TaskEndpoints.cs and T024 Pages/Tasks/Index.cshtml.cs
```

## Parallel Example: User Story 2

```text
After US1: T027 TaskMutationContractTests.cs, T028 TaskMutationPageTests.cs,
           T029 TaskAuditTests.cs
After T032: T033 Api/TaskEndpoints.cs and T034 Pages/Tasks/Edit.cshtml.cs
```

## Parallel Example: User Story 3

```text
After US1: T037 AdminSummaryContractTests.cs, T038 AdminSummaryPageTests.cs,
           T039 AdminBootstrapTests.cs
After T040: T041 Api/AdminEndpoints.cs and T042 Pages/Admin/Summary.cshtml.cs
```

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1 and Phase 2.
2. Complete T010–T026 for US1 using red/green/refactor cycles.
3. Stop at the US1 checkpoint and prove private task creation, listing, and persistence.
4. Demonstrate the MVP before adding task lifecycle or admin reporting.

### Incremental Delivery

1. Deliver US1 as the private-task MVP.
2. Add US2's editing, status, filtering, deletion, and audit trail.
3. Add US3's operator-created Admin and aggregate overview.
4. Run Phase 6's cross-cutting, performance, and operations checks.

## Notes

- Every checklist item uses an exact repository-relative path or named migration directory.
- Migrations have tool-generated timestamps; their exact filenames are determined by EF Core.
- `[P]` means file-level independence, not permission to skip prerequisite tests or gates.
- Do not treat a compile failure or test-harness failure as TDD's expected red result.
- The constitution requires API authentication, TDD, 90-day logs, and 500 ms verification.

