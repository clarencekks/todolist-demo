# UI Contract: Gallery-Inspired Look and Feel

## Shared shell

- Every existing route retains its current URL and authorization behavior.
- Pages share a top toolbar, grouped navigation, main content region, and clear page heading.
- At narrow widths, navigation remains discoverable and operable; primary actions and page content do not require horizontal page scrolling.
- Keyboard focus remains visible, navigation and form controls are reachable by keyboard, and controls keep meaningful labels.

## Route presentation

| Route | Primary content | Required visual states |
| --- | --- | --- |
| `/` | Product introduction and primary next step | Default, keyboard focus |
| `/Account/Login` | Sign-in form | Validation error, expired-session message |
| `/Account/Register` | Registration form | Validation error, duplicate-account error |
| `/Account/Logout` | Sign-out confirmation | Confirmation and completion |
| `/Tasks` | Filters, task creation, task list | Empty list, empty filter, validation, pending/completed rows |
| `/Tasks/Edit/{id}` | Task edit form | Validation error, saved result |
| `/Admin/Summary` | Aggregate metrics only | Empty/normal metrics, member denied-access state |

## Interaction and privacy guarantees

- Existing create, edit, filter, complete, restore, delete, sign-in, sign-out, and registration behaviors remain unchanged.
- Delete remains an explicit confirmation action.
- Validation and access errors remain readable and associated with the relevant context.
- The administrator view never renders task titles or notes.
- No board, Gantt, drag-and-drop, profile, or password-reset workflow is introduced by this visual refresh.

## Responsive acceptance

- At 375 px and 1280 px viewport widths, primary actions and content remain visible and usable.
- Long titles, notes, and validation messages wrap or otherwise remain readable without obscuring controls.
- Table or list content may adapt its presentation, but each task action remains reachable.
