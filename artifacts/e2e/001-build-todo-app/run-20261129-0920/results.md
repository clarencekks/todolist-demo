# E2E Results

- Run: 2026-11-29 09:17–09:22 UTC
- Environment: Local Development, SQLite `todolist.development.db`
- Base URL: `http://localhost:5274`
- Browser: Playwright MCP Chromium
- Data: synthetic member accounts and local E2E admin; no production data

| Case | Status | Result | Evidence |
| --- | --- | --- | --- |
| TC-001 | Passed | Registered a synthetic member, created the requested task, and observed it as pending. | [TC-001.png](TC-001.png) |
| TC-002 | Passed | Signed out and back in; the task remained in the member list. | [TC-002.png](TC-002.png) |
| TC-003 | Failed | Blank title was rejected and duplicate email registration was rejected. A 201-character title was silently truncated to 200 characters and accepted, contrary to the case expectation. | [TC-003a.png](TC-003a.png), [TC-003b.png](TC-003b.png), [TC-003c.png](TC-003c.png) |
| TC-004 | Passed | Member B saw only B's task; after switching back, member A saw A's tasks and not B's. | [TC-004-B.png](TC-004-B.png), [TC-004-A.png](TC-004-A.png) |
| TC-005 | Passed | Edited title, notes, and due date persisted after saving. | [TC-005.png](TC-005.png), [TC-005-fields.png](TC-005-fields.png) |
| TC-006 | Passed | Completed task appeared in the completed filter, disappeared from pending, then returned to pending after restore. | [TC-006-completed.png](TC-006-completed.png), [TC-006-pending.png](TC-006-pending.png) |
| TC-007 | Passed | Confirmed deletion of a dedicated synthetic task; it disappeared from the list. | [TC-007.png](TC-007.png) |
| TC-008 | Passed | Admin summary displayed aggregate counts without task content. Member access was denied with HTTP 403. | [TC-008-admin.png](TC-008-admin.png), [TC-008-member-denied.png](TC-008-member-denied.png) |
| TC-009 | Blocked | Not run: verifying expiration requires waiting 60 minutes or controlling the token clock, neither of which is configured for this browser run. | No execution screenshot; blocked before starting the case. |
