# Page and form contract

These routes are Razor Pages, not `/api` endpoints. All pages use the shared
layout. Protected pages validate the same 60-minute JWT as the API, read from
an HttpOnly, Secure, SameSite cookie. Form posts use antiforgery protection.

| Route | Access | Form/action | Visible result |
| --- | --- | --- | --- |
| `/Account/Register` | Visitor | Email and password; create Member | Sign-in or task list; duplicate/invalid input explained |
| `/Account/Login` | Visitor | Email and password; issue JWT cookie | Member task list or admin summary; invalid credentials explained |
| `/Account/Logout` | Signed-in user | POST to clear browser credential | Return to sign-in |
| `/Tasks` | Member | List tasks; filter pending/completed/all; create | Pending shown by default, newest first; empty state when none |
| `/Tasks/Edit/{id}` | Owner Member | Edit title, notes, due date | Updated task or validation/not-found message |
| `/Tasks` | Owner Member | Complete, reopen, confirm delete | Updated list and audit event for state change/delete |
| `/Admin/Summary` | Admin | View counts only | Member/pending/completed totals; no task content |

Pages call application services through PageModels. The `/api` routes expose
the same task behavior through Bearer authentication; browser forms do not
need to send the JWT as a JavaScript-accessible token. A member cannot open
another member's edit page. Login expiry returns the user to sign-in with a
clear message; unsaved form data is not represented as saved.

The runtime OpenAPI document and Swagger UI are development documentation.
Any document endpoint mapped under `/api` must require Bearer authentication.
