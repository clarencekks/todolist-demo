# Research: 待辦清單應用程式

## Decision 1: Single ASP.NET Core 10 application

**Decision**: Use one ASP.NET Core 10 Razor Pages application with shared services and
separate `/api` routes for the task and admin contracts. Pages use PageModels and services;
API handlers use the same services. Shared `_Layout.cshtml` renders common navigation.

**Rationale**: The constitution requires ASP.NET Core 10, PageModel or Service business
logic, a shared layout, and documented APIs. One deployable keeps the first release small.

**Alternatives considered**: Separate SPA and API adds a second deployable and browser
token storage concerns; Pages alone would leave the expected API contract unexercised.

## Decision 2: Initial sign-in without an anonymous API

**Decision**: Registration, login, and logout are Razor Page form routes, not `/api`
routes. Login issues a self-signed JWT containing `sub` and `role`, valid for exactly
60 minutes with no refresh token. The browser receives it in an HttpOnly, Secure,
SameSite cookie. Protected Pages validate that JWT from the cookie; `/api` accepts
the JWT **only** from `Authorization: Bearer`. Both paths share signature, issuer,
audience, expiry, and role validation. Forms use antiforgery protection.

**Rationale**: First-time visitors must be able to register and sign in before they have
a token, while the constitution requires every API to validate a Bearer token. An
anonymous Page route resolves that bootstrap problem. This route choice is a project
inference from the official Razor Pages authorization and antiforgery guidance, not an
official recommendation for custom token issuance.

**Alternatives considered**: An anonymous `/api/login` violates the constitution;
storing a browser token in local storage increases script exposure; a separate OIDC
provider conflicts with the constitution's self-built JWT rule.

**Security caveat**: Microsoft recommends standard OIDC/OAuth issuance and cautions
against minting access tokens directly from username/password requests. The
constitution requires a self-built JWT, so implementation must document this deliberate
project constraint and test token validation and credential handling thoroughly.

Sources: [JWT bearer guidance](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0),
[Razor Pages authorization](https://learn.microsoft.com/en-us/aspnet/core/razor-pages/security/authorization/conventions?view=aspnetcore-10.0),
[antiforgery guidance](https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0).

## Decision 3: Authorization and response semantics

**Decision**: Every `/api` request, including read requests, requires a valid Bearer
token. Missing, invalid, expired, or wrong-role credentials return 401 with a
`WWW-Authenticate: Bearer` challenge; no API redirects to a login page. Member
queries are filtered by the token subject. A task ID absent from that member's
filtered set returns 404 whether the task does not exist or belongs to someone else.
Admin overview requires the admin role and exposes counts only.

**Rationale**: This preserves the constitution's 401 rule and the specification's
ownership boundary while avoiding disclosure of another member's task existence.
ASP.NET Core defaults to 403 for an authenticated user lacking permission; the API
will override that result to 401 specifically to satisfy the constitution.

**Alternatives considered**: Default 403 is conventional but conflicts with the
constitution's wording; returning 401 for cross-owner task IDs would reveal existence
through differing 401/404 responses.

Sources: [401 and 403 semantics](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0),
[authorization response customization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/customizingauthorizationmiddlewareresponse?view=aspnetcore-10.0).

## Decision 4: EF Core 10 with SQLite for a single-instance first release

**Decision**: Use EF Core 10 Code First migrations against SQLite in local, test, and
initial single-instance deployment environments. Store timestamps as UTC DateTime and
due dates as date-only values. Review migrations before applying them. Use a persistent
database file and backups in deployment.

**Rationale**: SQLite avoids a separate database server for this small personal-task
application, and using the same provider in tests avoids provider-specific surprises.
The initial deployment is one application instance with a modest workload.

**Alternatives considered**: SQL Server is better suited to multi-instance/high-write
deployment but requires an external service for this demo. EF InMemory is not an
adequate integration-test substitute for relational behavior.

**Limits**: SQLite has migration and concurrent-write limitations. Reassess the provider
before multi-instance deployment or sustained write contention; such a change needs
new migration and performance validation.

Sources: [EF migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/),
[SQLite limitations](https://learn.microsoft.com/en-us/ef/core/providers/sqlite/limitations),
[testing strategy](https://learn.microsoft.com/en-us/ef/core/testing/choosing-a-testing-strategy).

## Decision 5: Contracts, logging, and verification

**Decision**: Use `Microsoft.AspNetCore.OpenApi` to generate the API contract and
Swagger UI for interactive development documentation. The runtime OpenAPI document,
if served under `/api`, must also require Bearer authentication. Use `ILogger` with
structured fields and Console provider in development; use Application Insights
with at least 90-day retention in production. Keep the
audit trail in the database for at least 90 days as well. Use xUnit unit tests for
services and WebApplicationFactory integration tests with SQLite for pages, API,
JWT/role rules, persistence, and audit events.

**Rationale**: This covers the constitution's documentation, provider, retention,
and TDD requirements. The checked-in contract provides an inspectable target before
the implementation exists.

**Alternatives considered**: `Console.WriteLine` and a custom log sink violate the
constitution; EF InMemory would not prove database behavior.

Sources: [OpenAPI support](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/overview?view=aspnetcore-10.0),
[logging providers](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/logging/?view=aspnetcore-10.0),
[integration tests](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-10.0).

## Decision 6: Reproducible performance gate

**Decision**: For the first release, validate each API operation against the
constitution's 500 ms limit in a Release build after warm-up, with 20 concurrent
virtual users, 100 member accounts, and up to 500 tasks per account over a 10-minute
run. Record the environment, dataset, request counts, maximum server response time,
and failures. Also measure the specification's 2-second user-visible outcome.

**Rationale**: The constitution requires the 500 ms target to be reproducible;
the specification separately measures visible task interactions. The load profile
is an explicit planning assumption, not a measured result.

**Alternatives considered**: A single local request would not represent the
agreed workload. Debug-mode timings would distort the result.

Source: [ASP.NET Core load testing](https://learn.microsoft.com/en-us/aspnet/core/test/load-tests).
