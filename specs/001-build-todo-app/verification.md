# Implementation Verification

## Environment

- Date: 2026-11-29
- SDK: .NET 10.0.404 installed locally under .tools/dotnet (ignored by Git).
- Test database: per-factory temporary SQLite files with EF Core migrations applied.
- This file records observed checks; unrun scenarios are not claimed as complete.

## Foundational TDD

- FoundationPolicyTests: 2 expected failures before HTTPS/antiforgery setup; 3
  passing tests after HTTPS, antiforgery, and environment provider wiring.
- LayoutTests: 1 expected failure while the root returned plain text; passing
  after the shared Razor layout and page shell were added.
- ModelMigrationTests: passing after InitialCreate migration was generated
  and applied to a temporary SQLite database.

## US1 red, green, refactor

- Before the registration pages and task routes existed, the US1 account,
  contract, member journey, and authentication test run had 8 expected
  behavior failures. The requests encountered missing target routes, not
  compilation or test setup errors.
- TodoServiceCreateTests failed with NotImplementedException before
  create/list/get behavior was implemented; it passed afterward.
- OpenApiContractTests failed while the protected document route was absent;
  it passed after OpenAPI generation and Bearer scheme wiring.
- After fixing HTML-encoded Chinese assertions in the test harness and
  refactoring the OpenAPI transformer to avoid a nullable warning,
  dotnet test Todolist.slnx --no-restore --verbosity quiet passed:
  2 unit tests and 14 integration tests, 0 failures.
- The independent P1 flow is covered by MemberJourneyTests: two members
  register, one creates a task, the other cannot see it, and the owner sees
  it again after logout and login. TaskCreateContractTests also confirms
  cross-owner API requests return 404.

## US2 red, green, refactor

- Initial run: 4 expected failures for missing edit/status/delete/audit behavior;
  the already-existing missing-task 404 check passed.
- After model, migration, service, API, and Page changes, the full solution
  test run passed: 2 unit and 21 integration tests, 0 failures.
- TaskMutationContractTests covers edit, complete, filter, reopen, delete,
  validation, and cross-owner denial. TaskMutationPageTests covers the same
  browser journey plus missing/expired cases. TaskAuditTests verifies actor
  and time records remain after deletion and that an audit insert failure
  rolls back the status change.

## US3 red, green, refactor

- AdminSummaryContractTests and AdminSummaryPageTests failed as expected before
  the admin endpoint and page existed. AdminBootstrapTests initially failed to
  compile because the bootstrap service had not been created yet.
- AdminSummaryService was implemented with three database COUNT queries; the
  unit count test was added after the integration red phase. This sequence is
  recorded as a TDD deviation from the specific T040 unit-test-first wording.
- The green full run passed 3 unit and 25 integration tests. Admin summary
  responses contain only member, pending, and completed counts. Member and
  missing credentials receive 401 from the API; the Member cannot open the
  admin page. Operator-created Admin uses bcrypt, duplicate creation fails,
  and public member registration cannot select the Admin role.

## Cross-cutting checks

- The initial CrossCuttingPolicyTests passed because the HTTPS redirect,
  Bearer policies, OpenAPI routes, and non-sensitive logger calls were already
  implemented. Eight API route variants return 401 without Bearer, HTTP
  redirects to HTTPS, seven implemented API operations appear in generated
  OpenAPI, and recorded log messages omit the test password and task notes.
- Follow-up contract tests failed because 401 responses had no JSON body and
  generated OpenAPI omitted their 401 response. The API now returns an
  `unauthorized` JSON error with a Bearer challenge for missing and wrong-role
  tokens, and generated OpenAPI lists 401 for protected operations. Both
  tests passed after the changes.
- After applying `dotnet format Todolist.slnx`, `dotnet format Todolist.slnx
  --verify-no-changes --no-restore --verbosity quiet` passed. `dotnet test
  Todolist.slnx --no-restore --verbosity quiet` passed 3 unit and 36
  integration tests with zero failures. The latest post-refactor run passed
  3 unit and 37 integration tests with zero failures.
- The Release load harness seeds 100 accounts with 500 tasks per account,
  warms for 30 seconds, then exercises 20 concurrent virtual users for 10
  minutes. It records each API operation's maximum latency and the page's
  95th-percentile latency. An initial 3-second smoke run after 1-second
  warm-up exposed a 630.26 ms status change. A process-wide write semaphore
  now serializes SQLite task writes to avoid lock contention. The next
  3-second smoke run had zero request errors, all API maximums below 70 ms,
  and page P95 at 379.75 ms.
- Full Release run: 600 seconds after 30-second warm-up, 100 accounts with
  500 seeded tasks each, 20 concurrent virtual users, zero request errors.
  Max response times (ms): admin 137.93 (3,440 requests), create 29.69
  (3,444), delete 35.48 (3,440), get 16.94 (3,439), list 20.37 (6,880),
  status 34.48 (3,457), update 32.02 (3,442). The task page had 3,440
  requests, max 63.83 ms and P95 16.56 ms. All measured API maxima were below
  500 ms and the page P95 was below 2 seconds in this environment.
- The harness uses ASP.NET Core TestServer in-process at a logical HTTPS URL.
  It measures the app pipeline and SQLite on this Windows machine, but excludes
  Kestrel network transport, TLS handshake, and remote provider latency.

## Production release gates

- Quickstart scenario 1 is exercised by MemberJourneyTests; scenario 2 by
  MemberJourneyTests and TaskMutationContractTests; scenario 3 by
  TaskMutationPageTests and TaskAuditTests; scenario 4 by AccountFlowTests and
  TaskMutationContractTests; scenario 5 by AdminSummaryPageTests and
  AdminSummaryContractTests; and scenario 6 by the expired-token checks in
  AuthenticationBoundaryTests and TaskMutationPageTests. These are automated
  HTTP/Razor checks, not a human usability study.
- A live Development Kestrel smoke check listened on
  `https://localhost:7284` and `http://localhost:5263`. HTTPS `/` returned
  200, HTTPS `/api/tasks` without Bearer returned 401, HTTPS Swagger UI
  returned 200, and HTTP `/api/tasks` redirected with 307 to HTTPS. The
  local certificate was generated but not trusted, so curl used `-k`; browser
  trust remains an operator check.
- Application Insights retention must be set to at least 90 days in the
  deployment workspace; that remote setting cannot be verified locally.
  Audit events have no automatic purge, so preserve the SQLite file and
  backups for at least 90 days. See `src/Todolist.Web/OPERATIONS.md`.
- A browser walkthrough, trusted HTTPS development certificate check, and
  backup restore exercise require an operator environment. The integration
  suite covers the matching app flows but does not replace those checks.
- SC-001 and SC-002 need a human usability sample to establish their stated
  90% completion rates; automated tests do not establish those rates.
