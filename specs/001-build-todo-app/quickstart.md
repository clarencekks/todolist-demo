# Quickstart validation: 待辦清單應用程式

This is the run and validation guide for the planned implementation. No
application code or .NET SDK is currently present in this workspace, so these
commands become runnable after `$speckit-implement` creates the projects.

## Prerequisites

- .NET 10 SDK and HTTPS development certificate.
- A writable local directory for the SQLite database.
- A non-checked-in JWT signing key of at least 32 random bytes, encoded for
  the application's configuration.
- A local `dotnet-ef` tool manifest supplied by implementation.

## Setup and run

From the repository root:

```powershell
dotnet --version
dotnet dev-certs https --trust
dotnet tool restore
dotnet restore
dotnet user-secrets set "Jwt:SigningKey" "<base64-encoded-random-32-byte-key>" --project src/Todolist.Web
dotnet ef database update --project src/Todolist.Web --startup-project src/Todolist.Web
dotnet run --project src/Todolist.Web -- --seed-admin
dotnet test
dotnet run --project src/Todolist.Web
```

The implementation must document the HTTPS URL printed by `dotnet run`.
The planned `--seed-admin` command must interactively request the admin email
and hidden password, create an Admin account, and never expose a public
admin-registration route. The `dotnet` command is unavailable in the current
environment, so no build or test has been run for this plan.

## Manual end-to-end scenarios

1. Open the HTTPS registration page. Create member A, sign in, and create a
   task. Sign out and sign in again; the task remains visible.
2. Create member B and a different task. Confirm each member sees only their
   own tasks, including when editing an ID copied from the other member.
3. As member A, edit a task, complete it, filter completed items, reopen it,
   then confirm deletion. Verify the list and audit record after each
   sensitive change.
4. Leave a title blank, exceed 200 characters, reuse an email, and edit an
   already-deleted task. Each action shows an understandable error without
   storing invalid data.
5. Sign in as the operator-created Admin. Verify the three counts and confirm
   that no task title or notes appear. A Member cannot open that page.
6. Let a session reach 60 minutes. Verify the user must sign in again and that
   an unsaved edit is not reported as saved.

## Automated and contract checks

- Run `dotnet test`. The suite must include service behavior tests and
  WebApplicationFactory integration tests using the SQLite provider.
- Exercise every operation in [openapi.yaml](contracts/openapi.yaml) with a
  valid member/admin Bearer token, then with no token, an expired token, and
  the wrong role. All `/api` failures for missing/invalid/wrong-role
  credentials must return 401; a task ID outside the member's filtered set
  returns 404. Confirm the OpenAPI document matches actual responses.
- Check that a status change or deletion creates an audit event with actor
  and UTC timestamp, and that the event remains after task deletion.
- Keep red-test, green-test, and post-refactor results for each behavior
  change as required by the constitution.

## Performance and operations checks

Run a Release build under the profile in [research.md](research.md): 20
concurrent virtual users, 100 accounts, up to 500 tasks per account, for
10 minutes after warm-up. Record environment, dataset, request counts, and
maximum server response time; each API operation must stay within 500 ms.
Separately verify that at least 95% of user-visible task actions complete
within 2 seconds.

Before production use, verify HTTPS enforcement, backup and migration
procedure, durable `ILogger` provider, and at least 90-day log and audit
retention. Do not store passwords, tokens, or task notes in logs.
