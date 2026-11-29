# Tasks: Gallery-Inspired UI Look and Feel

**Input**: Design documents from `specs/002-gallery-inspired-ui/`

**Prerequisites**: `plan.md`, `spec.md`, `research.md`, `data-model.md`, `contracts/ui-contract.md`, `quickstart.md`

**Tests**: Constitution requires test-first behavior changes. This visual-only feature adds browser acceptance coverage to the documented Playwright MCP scenarios before changing the corresponding views. No new unit or API contract tests are needed because business behavior and data contracts remain unchanged.

**Organization**: Tasks are grouped by user story for independently verifiable delivery.

## Phase 1: Setup

**Purpose**: Prepare the validation guide for implementation and browser review.

- [X] T001 [P] Add a route-by-route screenshot and viewport checklist to `specs/002-gallery-inspired-ui/quickstart.md`.

---

## Phase 2: Foundational

**Purpose**: Establish shared presentation primitives required by every story.

**⚠️ CRITICAL**: Complete this phase before user-story styling begins.

- [X] T002 Add shared color, spacing, surface, typography, and visible-focus tokens to `src/Todolist.Web/wwwroot/css/site.css` without changing page behavior.

**Checkpoint**: Shared visual primitives are ready for the shell and page-specific layouts.

---

## Phase 3: User Story 1 - Navigate a Consistent App Shell (Priority: P1) 🎯 MVP

**Goal**: Give every route a recognizable business-app toolbar, grouped navigation, page hierarchy, and responsive behavior.

**Independent Test**: Visit home, member, account, and admin routes at 1280 px and 375 px; verify shared shell, current-page context, keyboard navigation, and no horizontal page scrolling.

### Acceptance coverage for User Story 1

- [X] T003 [US1] Add Playwright MCP scenarios for shared shell, current-page navigation, keyboard focus, and narrow viewport behavior to `specs/001-build-todo-app/e2e-testing.md` before changing the shell.

### Implementation for User Story 1

- [X] T004 [US1] Restructure the shared toolbar, grouped navigation, main content landmark, and active route presentation in `src/Todolist.Web/Pages/Shared/_Layout.cshtml` while preserving all existing destinations.
- [X] T005 [US1] Style the shared toolbar, navigation, responsive collapse, focus indicators, and content frame in `src/Todolist.Web/wwwroot/css/site.css` for desktop and mobile widths.

**Checkpoint**: All existing routes retain their URLs and render a consistent, keyboard-usable shell at both target widths.

---

## Phase 4: User Story 2 - Manage Tasks in a Clear Workspace (Priority: P1)

**Goal**: Make task filters, create/edit forms, task details, and task actions easy to scan and operate.

**Independent Test**: As a synthetic member, create, edit, filter, complete, restore, and delete tasks at 1280 px and 375 px; verify empty and validation states remain understandable.

### Acceptance coverage for User Story 2

- [X] T006 [US2] Add Playwright MCP checks for task workspace hierarchy, create/edit validation, empty/filter states, task actions, and mobile usability to `specs/001-build-todo-app/e2e-testing.md` before changing task views.

### Implementation for User Story 2

- [X] T007 [P] [US2] Restructure filters, create-task form, empty state, and task list markup in `src/Todolist.Web/Pages/Tasks/Index.cshtml` while preserving existing form handlers and accessible labels.
- [X] T008 [P] [US2] Restructure task edit form markup in `src/Todolist.Web/Pages/Tasks/Edit.cshtml` while preserving existing fields, validation summary, and form submission behavior.
- [X] T009 [US2] Style task filters, list rows, actions, forms, empty states, errors, and responsive task content in `src/Todolist.Web/wwwroot/css/site.css` without changing task business rules.

**Checkpoint**: Existing task flows work unchanged and remain usable at both target widths.

---

## Phase 5: User Story 3 - Use Account and Admin Pages with the Same Visual Language (Priority: P2)

**Goal**: Bring account forms and aggregate administrator metrics into the shared visual system without changing authentication or data visibility.

**Independent Test**: Visit sign-in, registration, sign-out, and admin summary as the appropriate synthetic users at desktop and mobile widths; confirm clear feedback and denied member access.

### Acceptance coverage for User Story 3

- [X] T010 [US3] Add Playwright MCP checks for account forms, validation/expired states, sign-out confirmation, aggregate-only admin summary, and member denial to `specs/001-build-todo-app/e2e-testing.md` before changing these views.

### Implementation for User Story 3

- [X] T011 [P] [US3] Align sign-in, registration, and sign-out page hierarchy and form feedback with the shared shell in `src/Todolist.Web/Pages/Account/Login.cshtml`, `src/Todolist.Web/Pages/Account/Register.cshtml`, and `src/Todolist.Web/Pages/Account/Logout.cshtml`.
- [X] T012 [P] [US3] Present administrator aggregate metrics with clear visual grouping while retaining aggregate-only content in `src/Todolist.Web/Pages/Admin/Summary.cshtml`.
- [X] T013 [US3] Style account forms, validation/expired feedback, sign-out confirmation, summary metrics, and denied-access presentation in `src/Todolist.Web/wwwroot/css/site.css`.

**Checkpoint**: Account and admin pages share the design language, existing access boundaries remain effective, and no task details appear in the summary.

---

## Phase 6: Polish and Cross-Cutting Validation

**Purpose**: Verify all stories together and preserve evidence.

- [X] T014 [P] Update `specs/002-gallery-inspired-ui/quickstart.md` with final runnable route, viewport, keyboard, account, and task-flow validation steps.
- [X] T015 Run the documented Playwright MCP scenarios from `specs/001-build-todo-app/e2e-testing.md` at 375 px and 1280 px; save per-case screenshots and results under `artifacts/e2e/002-gallery-inspired-ui/`.
- [X] T016 Review all seven routes and `src/Todolist.Web/wwwroot/css/site.css` for keyboard focus, readable contrast, long-content wrapping, unchanged route behavior, and absence of new UI dependencies.

---

## Dependencies and Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No code prerequisites.
- **Foundational (Phase 2)**: Depends on T001; blocks all user-story presentation work.
- **User Story 1 (Phase 3)**: Depends on T002; MVP shell and navigation.
- **User Story 2 (Phase 4)**: Depends on T002 and T003 because its acceptance scenarios extend the same E2E document; task view markup can proceed in parallel with US1 view markup after T006.
- **User Story 3 (Phase 5)**: Depends on T002 and T006 because its acceptance scenarios extend the same E2E document; account/admin view markup can proceed in parallel with other page markup after T010.
- **Polish (Phase 6)**: Depends on all selected stories.

### User Story Dependencies

- **US1 (P1)**: Starts after T002; no dependency on another story.
- **US2 (P1)**: Acceptance coverage follows T003 to avoid concurrent edits to the E2E document; implementation follows T006 and T002.
- **US3 (P2)**: Acceptance coverage follows T006 for the same shared-document reason; implementation follows T010 and T002.

### Within Each User Story

- Add or update browser acceptance coverage before changing the related view.
- Keep behavior in existing PageModels and services; presentation tasks must not change business rules.
- Complete shared CSS after parallel markup tasks that rely on its class names.
- Capture expected and failure states in Playwright MCP screenshots.

## Parallel Opportunities

- T007 and T008 edit separate task view files and can proceed in parallel after T006.
- T011 and T012 edit separate account/admin view files and can proceed in parallel after T010.
- T014 can be prepared alongside final view work because it edits only the feature quickstart; T015 begins after implementation is integrated.
- CSS tasks T005, T009, and T013 share one file and must be done sequentially to avoid conflicts.

## Parallel Example: User Story 2

```text
After T006:
Task: T007 — update task list view markup in src/Todolist.Web/Pages/Tasks/Index.cshtml
Task: T008 — update edit view markup in src/Todolist.Web/Pages/Tasks/Edit.cshtml
Then complete T009 for their shared styling in src/Todolist.Web/wwwroot/css/site.css.
```

## Implementation Strategy

### MVP First (User Story 1)

1. Complete T001 and T002.
2. Complete T003, then T004 and T005.
3. Validate the shell at desktop/mobile widths and across authenticated/unauthenticated routes.
4. Stop at the US1 checkpoint before proceeding to task-specific redesign.

### Incremental Delivery

1. Deliver US1 shared shell and navigation.
2. Deliver US2 task workspace while preserving all existing task operations.
3. Deliver US3 account and admin consistency.
4. Complete T014–T016 for cross-route responsive, accessibility, and regression review.

### Suggested MVP Scope

User Story 1 only: it establishes the visual shell and navigation used by all other routes.
