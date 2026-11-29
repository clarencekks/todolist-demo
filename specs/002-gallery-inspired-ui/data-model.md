# Data Model: Gallery-Inspired UI Look and Feel

## Scope

This feature changes presentation only. It adds no entities, fields, relationships, persistence rules, or state transitions.

## Existing entities presented by the UI

### Task

- **Identity and ownership**: Existing task identity and member ownership remain unchanged.
- **Displayed attributes**: Title, optional notes, optional due date, and pending/completed state.
- **Validation**: Existing title length and required-field rules remain authoritative.
- **State transitions**: Pending → completed; completed → pending; deletion remains confirmed and audited.
- **Visibility**: Members continue to see only their own tasks. The administrator summary does not expose task titles or notes.

### Account

- **Identity and role**: Existing member/admin identity and authorization remain unchanged.
- **Presentation effects**: Role determines access to member task pages or aggregate administrator summary, exactly as today.
- **Sensitive data**: Passwords, JWTs, and private task information are never added to presentation metadata or logs.

## Migration impact

None. Existing SQLite schema and migrations are unchanged.
