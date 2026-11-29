# Quickstart: Gallery-Inspired UI Look and Feel

## Prerequisites

- .NET 10 SDK and the repository's restored dependencies.
- A local development database with migrations applied.
- A local development JWT signing key configured as described in the root README.
- A synthetic member account and the local E2E administrator from `specs/001-build-todo-app/e2e-testing.md`.
- The application running on its local Development HTTP URL.
- Configured Playwright MCP browser tools.

## Browser validation

1. Open each route in [ui-contract.md](contracts/ui-contract.md): `/`, `/Account/Login`, `/Account/Register`, `/Account/Logout`, `/Tasks`, `/Tasks/Edit/{id}`, and `/Admin/Summary`.
2. For every route, capture desktop at 1280 px and mobile at 375 px; check clipping and horizontal page overflow.
3. Navigate with keyboard only; verify visible focus and reachability of navigation, fields, filters, and primary actions.
4. As a synthetic member, create a task, edit its title/notes/due date, filter it, complete it, restore it, and delete a dedicated test task after confirmation.
5. Check empty-list, empty-filter, validation, expired-session, and delete-confirmation states with synthetic data.
6. As the test administrator, verify only aggregate metrics appear. Sign in as a member and confirm administrator access remains denied.
7. Run TC-001 through TC-008 and TC-010 through TC-012 in `specs/001-build-todo-app/e2e-testing.md`; record TC-009 as blocked unless token expiry can be controlled without waiting 60 minutes.
8. Inspect browser console and network failures; capture a screenshot for each executed case and state as required by the E2E instructions.

For each route, record its desktop and mobile evidence in the checklist below. Use a unique run ID for synthetic account and task names. The documented local admin account is only for the local development database.

## Route-by-route evidence checklist

| Route | Desktop | Mobile | Keyboard focus | Expected content |
| --- | --- | --- | --- | --- |
| `/` | [ ] | [ ] | [ ] | Intro and primary next step |
| `/Account/Login` | [ ] | [ ] | [ ] | Sign-in form and validation/expired feedback |
| `/Account/Register` | [ ] | [ ] | [ ] | Registration form and validation feedback |
| `/Account/Logout` | [ ] | [ ] | [ ] | Explicit sign-out confirmation |
| `/Tasks` | [ ] | [ ] | [ ] | Filters, create form, empty/list states, task actions |
| `/Tasks/Edit/{id}` | [ ] | [ ] | [ ] | Title, notes, due date, save/cancel |
| `/Admin/Summary` | [ ] | [ ] | [ ] | Aggregate metrics only; member denied state |

## Expected outcomes

- All current routes and workflows remain functional.
- The shared shell and page hierarchy are coherent on desktop and mobile.
- Primary actions remain available at both viewport sizes without horizontal page scrolling.
- Keyboard focus is visible and all core actions are reachable.
- No restricted task details appear in administrator views.
- No new component framework, licensing setup, or unrelated workflow is required.
