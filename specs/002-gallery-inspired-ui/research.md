# Research: Gallery-Inspired UI Look and Feel

## Decision 1: Use the gallery as a visual reference only

- **Decision**: Recreate the high-level business-app presentation—top toolbar, grouped side navigation, clear content hierarchy, restrained surfaces, and consistent form/list patterns—using existing project capabilities.
- **Rationale**: The requested scope is look and feel only. Keeping the current server-rendered pages avoids adding a component framework and preserves established behavior.
- **Alternatives considered**: Adopt DevExtreme controls and its client build pipeline; rejected because the user explicitly excluded DevExtreme. Rebuild the gallery's board and Gantt workflows; rejected because those are new product capabilities, not visual styling.

## Decision 2: Keep presentation shared and behavior local

- **Decision**: Keep the shared application shell and global design tokens/styles centralized; retain page-specific markup for page content and the existing PageModel/service behavior.
- **Rationale**: The project already uses a shared Razor layout and a central stylesheet. This supports consistency without coupling business logic to presentation.
- **Alternatives considered**: Add a new frontend application or duplicate navigation and styles per route; rejected because they increase complexity and risk inconsistent behavior.

## Decision 3: Validate the visual change through representative route and viewport coverage

- **Decision**: Check all seven routes, existing task/account flows, keyboard focus, and 375 px/1280 px layouts with browser-based verification.
- **Rationale**: A shared shell can render differently across authenticated, unauthenticated, member, and administrator pages; desktop-only review would miss mobile and access-state regressions.
- **Alternatives considered**: Validate only the task list; rejected because account and administrator pages also share the shell and have distinct access states.

## Resolved Unknowns

- UI component library: none; no new dependency.
- Data persistence or public interface changes: none.
- Gallery workflows outside current product scope: excluded.
- Target viewports: 375 px mobile and 1280 px desktop, matching the measurable specification.
