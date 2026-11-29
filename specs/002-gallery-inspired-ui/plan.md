# Implementation Plan: Gallery-Inspired UI Look and Feel

**Branch**: `002-gallery-inspired-ui` | **Date**: 2026-11-29 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `specs/002-gallery-inspired-ui/spec.md`

## Summary

Refresh the seven existing user-facing routes with a coherent business-app shell inspired by the DevExtreme ASP.NET UI Template Gallery. Keep the current Razor Pages, CSS-based styling, forms, routes, authentication, authorization, and task behavior. Use no DevExtreme controls, package, or unrelated gallery workflows. Prioritize a top toolbar, grouped left navigation, consistent content hierarchy, responsive behavior, accessible focus states, and clear feedback.

## Technical Context

**Language/Version**: C# / .NET 10; HTML and CSS for presentation

**Primary Dependencies**: Existing ASP.NET Core Razor Pages and built-in browser capabilities; no new UI framework or component dependency

**Storage**: Existing SQLite database; no schema or stored-data changes

**Testing**: Existing unit and integration test projects; documented Playwright MCP E2E cases for browser flows and responsive checks

**Target Platform**: Current desktop and mobile web browsers

**Project Type**: Server-rendered web application

**Performance Goals**: Preserve current page response expectations; the visual refresh must not add noticeable delay or block primary actions

**Constraints**: Preserve route behavior, forms, validation, authorization, task ownership, accessibility, and existing API contracts. No DevExtreme, licensing dependency, task board, Gantt view, or external demo data.

**Scale/Scope**: Seven existing user-facing routes—home, sign-in, registration, sign-out, task list, task edit, and administrator summary—plus their shared application shell.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- Shared layout and centralized visual resources: **PASS**. The design keeps common shell and styling shared.
- Layering and TDD: **PASS**. UI behavior will be captured in browser-facing acceptance checks; business rules stay in existing PageModel/service layers.
- Security and privacy: **PASS**. No authentication, authorization, ownership, cookie, or summary-data behavior changes.
- API and persistence compatibility: **PASS**. No endpoint, schema, migration, or data-retention changes.
- HTTPS and accessibility: **PASS**. Existing environment security behavior remains; UI retains keyboard access, visible focus, labels, and readable contrast.
- Performance: **PASS**. No client framework or heavy UI dependency is introduced.

## Project Structure

### Documentation (this feature)

```text
specs/002-gallery-inspired-ui/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
└── contracts/
    └── ui-contract.md
```

### Source Code (repository root)

```text
src/Todolist.Web/
├── Pages/
│   ├── Index.cshtml
│   ├── Shared/_Layout.cshtml
│   ├── Account/{Login,Register,Logout}.cshtml
│   ├── Tasks/{Index,Edit}.cshtml
│   └── Admin/Summary.cshtml
└── wwwroot/css/site.css

tests/
├── Todolist.UnitTests/
└── Todolist.IntegrationTests/

specs/001-build-todo-app/e2e-testing.md
```

**Structure Decision**: Keep the existing single ASP.NET Core web project and shared Razor layout. Update existing page markup only where required for the visual hierarchy; centralize shared presentation in the existing stylesheet. Add no client-side project or data layer.

## Phase 0: Research

See [research.md](research.md). The visual reference and project constraints are resolved; no open technical unknowns remain.

## Phase 1: Design

- [Data model](data-model.md): confirms existing task/account entities and no data changes.
- [UI contract](contracts/ui-contract.md): defines page-shell, route, responsive, accessibility, and feedback expectations.
- [Quickstart](quickstart.md): defines browser validation and preservation checks.

## Constitution Check — Post Design

- UI remains within the shared layout and existing web project: **PASS**.
- No DevExtreme package, external service, database migration, or API change: **PASS**.
- Existing behavior and access controls remain testable and protected: **PASS**.
- Responsive, keyboard, contrast, and focus expectations are included in validation: **PASS**.
- No constitution violations or complexity exceptions require tracking.

## Complexity Tracking

No constitution violations.
