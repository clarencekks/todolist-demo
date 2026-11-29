# Gallery-Inspired UI E2E Results

- Date: 2026-11-29 (UTC)
- Base URL: `http://localhost:5288` (Development over local HTTP)
- Browser: Playwright MCP Chromium
- Data: local development SQLite database; synthetic member accounts and task titles
- Result: TC-001 through TC-008 and TC-010 through TC-012 passed after fixes. TC-009 exposed and verified a redirect query bug; the post-fix expiry notice passed.
- Screenshots: this directory; each evidence filename is listed below.

| Case | Status | Result and evidence |
| --- | --- | --- |
| TC-001 | passed | Registered a synthetic member and created a pending task. `TC001-created-task.png` |
| TC-002 | passed | Signed out and back in; the task remained in the member list. `TC002-login-persisted-task.png` |
| TC-003 | passed | Blank and 201-character task titles were rejected; duplicate registration showed an error. `TC011-validation-after-fix.png`, `TC003-long-title.png`, `TC003-duplicate-register.png` |
| TC-004 | passed | Member B saw only B's task; member A's list did not show B's task. `TC004-member-b-empty.png`, `TC004-member-b.png`, `TC004-member-a-isolated.png` |
| TC-005 | passed | Updated task title, notes, and due date and confirmed the saved list entry. `TC005-edited-task.png` |
| TC-006 | passed | Completed a task, found it under the completed filter, and restored it. `TC006-completed.png`, `TC006-restored.png` |
| TC-007 | passed | Confirmed the delete dialog and accepted it; the item disappeared. The Playwright MCP screenshot tool cannot capture a native browser dialog, so the saved evidence is the post-delete state. `TC007-deleted.png` |
| TC-008 | passed | Administrator summary showed aggregate counts only; a member received HTTP 403 for the admin route. `TC012-admin-1280.png`, `TC008-member-denied.png` |
| TC-009 | passed after fix | The 60-minute JWT expired during a submit attempt; the app redirected to sign-in. That revealed `expired=1` was not parsed as a Boolean and produced a model-binding error. Changed the redirect to `expired=true`, rebuilt successfully, and verified the expiry notice with that route. The unmodified failure is preserved as `TC009-session-expired.png`; the fixed notice is `TC009-session-expired-fixed.png`. A second 60-minute wait was not needed. |
| TC-010 | passed | Checked all seven routes at desktop and mobile widths, keyboard focus, active navigation, and horizontal overflow. `TC010-home-1280.png`, `TC010-home-375.png`, `TC010-login-1280.png`, `TC010-login-375.png`, `TC010-register-1280.png`, `TC010-register-375.png`, `TC012-logout-1280.png`, `TC012-logout-375.png`, `TC011-list-1280.png`, `TC011-list-375.png`, `TC011-edit-1280.png`, `TC011-edit-375.png`, `TC012-admin-1280.png`, `TC012-admin-375.png`, `TC010-keyboard-focus.png` |
| TC-011 | passed | Verified empty, validation, task list, edit, completed filter, restore, delete, and mobile task layout. A valid empty summary is hidden; an error summary remains visible. `TC011-empty-1280.png`, `TC011-empty-375.png`, `TC011-empty-after-fix.png`, `TC011-validation-after-fix.png`, `TC011-list-1280.png`, `TC011-list-375.png`, `TC011-edit-1280.png`, `TC011-edit-375.png`, `TC006-completed.png`, `TC007-deleted.png` |
| TC-012 | passed | Reviewed sign-in, registration, sign-out, aggregate admin summary, and member denial at desktop/mobile widths. `TC012-login-1280.png`, `TC010-login-375.png`, `TC012-register-1280.png`, `TC010-register-375.png`, `TC012-logout-1280.png`, `TC012-logout-375.png`, `TC012-admin-1280.png`, `TC012-admin-375.png`, `TC008-member-denied.png` |

## Cross-route review

- No horizontal page overflow at the tested 375 px viewport on home, login, registration, task list/edit, or admin summary. The observed document width matched the viewport.
- Keyboard Tab showed a visible focus ring on the brand/navigation. Form fields retained associated labels.
- The mobile task table reflows into labeled cards; long task titles use `overflow-wrap: anywhere`.
- The favicon endpoint returned HTTP 200 with `image/svg+xml`.
- The only browser console errors during the final route checks were expected HTTP 403 responses from the member/admin denial scenario.
- No UI package, client framework, database migration, or route was added.

## Build

`dotnet build src/Todolist.Web/Todolist.Web.csproj --no-restore -p:UseAppHost=false -p:OutputPath='../../artifacts/build/'` succeeded with 0 warnings and 0 errors after the expired-session redirect fix.
