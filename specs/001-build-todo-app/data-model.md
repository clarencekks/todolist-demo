# Data Model: 待辦清單應用程式

## User

| Field | Type | Rules |
| --- | --- | --- |
| Id | UUID | Primary key; generated on registration or admin bootstrap |
| Email | Text | Required; valid email format; display value |
| NormalizedEmail | Text | Required; lowercase canonical form; unique index |
| PasswordHash | Text | Required; bcrypt hash only; never returned or logged |
| Role | Enum | `Member` or `Admin`; registration always creates `Member` |
| CreatedAtUtc | UTC timestamp | Required; immutable |

One user owns zero or more TodoItems. Admin accounts are provisioned by an
operator-only bootstrap command, never by public registration.

## TodoItem

| Field | Type | Rules |
| --- | --- | --- |
| Id | UUID | Primary key |
| OwnerUserId | UUID | Required reference to User; indexed |
| Title | Text | Required; trim ends; 1–200 characters after trim |
| Notes | Text? | Optional; may be empty |
| DueDate | Date? | Optional calendar date; past dates allowed |
| Status | Enum | `Pending` or `Completed`; default `Pending` |
| CreatedAtUtc | UTC timestamp | Required; immutable |
| UpdatedAtUtc | UTC timestamp | Required; set on creation and each edit or status change |

Indexes: `(OwnerUserId, CreatedAtUtc DESC)` for the default list and
`(OwnerUserId, Status, CreatedAtUtc DESC)` for filtered lists. Member reads
and writes must constrain by `OwnerUserId` from the validated identity.

State transitions:

```text
Pending   --complete--> Completed
Completed --reopen----> Pending
Pending or Completed --delete--> removed from active TodoItems
```

Deleting a TodoItem does not delete its AuditEvent. A missing ID and an ID
owned by another member return the same not-found result after owner filtering.

## AuditEvent

| Field | Type | Rules |
| --- | --- | --- |
| Id | UUID | Primary key |
| ActorUserId | UUID | Required reference to User |
| TargetTodoId | UUID | Required identifier; no cascading TodoItem foreign key |
| Action | Enum | `StatusChanged` or `Deleted` |
| OccurredAtUtc | UTC timestamp | Required; immutable |
| OldStatus | Enum? | Required for `StatusChanged`; null for `Deleted` |
| NewStatus | Enum? | Required for `StatusChanged`; null for `Deleted` |

Write the TodoItem mutation and its AuditEvent in one database transaction.
Keep audit records for at least 90 days; no automatic cleanup may remove newer
records. Audit data contains identifiers and status values, not task titles,
notes, passwords, or tokens.

## Data rules and migration checks

- EF Core 10 Code First migrations own the schema. Review the migration before
  applying it to any existing database.
- Unique `NormalizedEmail` is the final guard against concurrent duplicate
  registrations; application validation still returns a friendly error.
- Persist all timestamps in UTC. Present them in the user's local time; due
  dates remain calendar dates without time-zone conversion.
- Delete must remove only the member's TodoItem and retain the corresponding
  audit record. Back up the SQLite file before production migrations.
