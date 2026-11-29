# Development Technical User Manual / 開發技術使用手冊

This manual explains how this repository uses Spec Kit, Codex skills, MCP tools, and browser end-to-end (E2E) scenarios to design, implement, and verify the Todolist application. It is bilingual: English first, followed by Traditional Chinese in each section.

本手冊說明本專案如何使用 Spec Kit、Codex skills、MCP 工具及瀏覽器端對端（E2E）案例，來規劃、實作及驗證 Todolist 應用程式。每節先列英文，再列繁體中文。

## 1. What this project uses / 本專案使用的工具

| Tool / 工具 | How it is used / 用途 |
| --- | --- |
| Spec Kit / `$speckit-*` skills | Convert requests into specifications, designs, ordered tasks, and implementation work. The skills are invoked in a Codex conversation, not in PowerShell. / 將需求整理成規格、設計、有順序的工作項目及實作；在 Codex 對話中呼叫，不是在 PowerShell 執行。 |
| Project constitution | Sets project-wide engineering and security rules that feature artifacts and implementation should follow. / 訂定各功能規格與實作都應遵循的工程及安全規則。 |
| Playwright MCP | Lets Codex operate a browser to exercise documented UI flows and capture screenshots. / 讓 Codex 操作瀏覽器、執行已文件化的 UI 流程並擷取截圖。 |
| .NET CLI and EF Core CLI | Restore, build, test, run the app, and apply database migrations. These are shell commands. / 還原、建置、測試、啟動應用程式及套用資料庫 migration；這些才是終端機命令。 |
| Mermaid in Markdown | Documents architecture and workflow diagrams as text in `docs/architecture.md`. / 以 Markdown 文字記錄架構與流程圖，見 `docs/architecture.md`。 |

The application is an ASP.NET Core 10 Razor Pages app with a Bearer JWT API and SQLite via EF Core. See [architecture and libraries](architecture.md) for the runtime components and package list.

本應用程式使用 ASP.NET Core 10 Razor Pages、Bearer JWT API，以及透過 EF Core 存取 SQLite。執行元件和套件清單請參閱[架構與函式庫](architecture.md)。

## 2. Source of truth and artifact locations / 規範來源與文件位置

- `.specify/memory/constitution.md`: project-wide rules, including architecture, security, TDD, logging, and governance. Read this before shaping a feature.
- `specs/001-build-todo-app/`: original application feature artifacts and its browser E2E case catalog.
- `specs/002-gallery-inspired-ui/`: UI refresh specification, plan, task list, UI contract, and quickstart.
- `.agents/skills/`: repository-provided Codex skill instructions for Spec Kit workflows and E2E testing.
- `.specify/templates/` and `.specify/scripts/powershell/`: templates and helper scripts used by Spec Kit artifact workflows.
- `.codex/config.toml`: Codex project settings and Playwright MCP server launch configuration.
- `artifacts/e2e/`: dated E2E run reports and screenshots; use a new run directory instead of overwriting prior evidence.

- `.specify/memory/constitution.md`：專案層級規則，包括架構、安全、TDD、日誌及治理；開始規劃功能前先閱讀。
- `specs/001-build-todo-app/`：原始應用功能文件及瀏覽器 E2E 案例清單。
- `specs/002-gallery-inspired-ui/`：UI 改版的規格、計畫、工作清單、UI 契約及 quickstart。
- `.agents/skills/`：本 repository 提供的 Codex Spec Kit 與 E2E skill 指示。
- `.specify/templates/` 與 `.specify/scripts/powershell/`：Spec Kit 文件流程使用的範本與輔助腳本。
- `.codex/config.toml`：Codex 專案設定及 Playwright MCP 伺服器啟動設定。
- `artifacts/e2e/`：附日期的 E2E 執行報告和截圖；每次使用新的執行目錄，不要覆寫舊證據。

## 3. Spec Kit process / Spec Kit 流程

The normal feature cycle is **constitution → specify → review → plan → review → tasks → implement → verify**. The first feature established the constitution; later features reuse it. The repository workflow registry also describes the core `specify → plan → tasks → implement` sequence with review gates after specification and plan. In Codex, invoke the corresponding `$speckit-*` skills one step at a time so you can inspect and correct each artifact before advancing.

一般功能流程為 **constitution → specify → review → plan → review → tasks → implement → verify**。第一個功能先建立 constitution，後續功能沿用。repository 的 workflow registry 亦記錄 `specify → plan → tasks → implement` 核心流程，並在規格和計畫後設審查關卡。於 Codex 中逐步呼叫對應的 `$speckit-*` skills，先檢視並修正產出，再進入下一步。

```mermaid
flowchart TD
    A[Read constitution / 閱讀憲章] --> B[Specify request / 撰寫需求規格]
    B --> C{Review spec / 審查規格}
    C -- revise / 修訂 --> B
    C -- approve / 通過 --> D[Plan design / 設計計畫]
    D --> E{Review plan / 審查計畫}
    E -- revise / 修訂 --> D
    E -- approve / 通過 --> F[Generate tasks / 產生工作清單]
    F --> G[Implement tasks / 實作工作項目]
    G --> H[Run relevant checks / 執行相關驗證]
    H --> I[Record results and evidence / 記錄結果與證據]
```

### Core commands / 核心命令

| Command in Codex / Codex 命令 | Purpose and typical output / 用途與典型產出 | When to use / 使用時機 |
| --- | --- | --- |
| `$speckit-constitution` | Establish or amend project rules in `.specify/memory/constitution.md`, including version and amendment notes. / 建立或修訂專案規則，並記錄版本及修訂說明。 | Once when setting project standards; again only when project-wide principles change. / 初次訂立規範，或專案層級原則改變時再次使用。 |
| `$speckit-specify <feature request>` | Translate a natural-language request into a feature directory, `spec.md`, and requirements checklist. / 將自然語言需求轉為功能目錄、`spec.md` 和需求檢查表。 | Start a new feature or materially revise its requirements. / 開始新功能或實質調整需求時。 |
| `$speckit-plan` | Develop technical approach and supporting design artifacts such as `plan.md`, research, data model, contracts, and quickstart. / 擬定技術方案，並整理計畫、研究、資料模型、契約和 quickstart 等文件。 | After the spec is reviewed and understood. / 規格審閱完成後。 |
| `$speckit-tasks` | Convert the design into dependency-ordered, reviewable tasks in `tasks.md`. / 將設計轉成有相依順序、可檢視的 `tasks.md` 工作項目。 | After plan and supporting artifacts are ready. / 計畫及支援文件完成後。 |
| `$speckit-implement` | Process the feature task list and implement the planned work; update task status and relevant evidence as directed by the skill. / 依功能工作清單執行實作，並按 skill 要求更新狀態和驗證證據。 | After reviewing tasks and confirming their scope. / 檢視並確認工作清單範圍後。 |

The `$` notation is the Codex skill invocation style installed in this repository. The equivalent Spec Kit workflow is not a `dotnet`, `npm`, or PowerShell command. Provide the feature description after `specify` when invoking it; for subsequent commands, verify that the intended feature artifacts are active/current before running them. If a command is exposed under a different name in another integration, follow that integration's command catalog.

`$` 是本 repository 中 Codex skill 的呼叫格式。Spec Kit 工作流程不是 `dotnet`、`npm` 或 PowerShell 命令。呼叫 `specify` 時附上功能需求；執行後續命令前，確認目前選取的是預期功能文件。若其他整合環境顯示不同命令名稱，請依該環境的命令清單操作。

### Review and gap-finding commands / 審查與補漏命令

These are available repository skills, but are not all mandatory steps in the registered full-cycle workflow:

以下為 repository 提供的 skills，但並非全部都是已登記完整流程的必經步驟：

- `$speckit-clarify`: identify unclear or conflicting requirements and update the specification based on answers. Use before planning when a requirement materially affects scope, security, or acceptance. / 找出含糊或互相矛盾的需求，依回答更新規格；當不確定內容會影響範圍、安全或驗收時，在計畫前使用。
- `$speckit-checklist`: generate a tailored requirements review checklist. Use when reviewers need an explicit acceptance-quality pass. A checklist is a review aid, not proof that implementation is done. / 產生需求審查清單，供審查者明確核對驗收品質；清單是審查工具，不代表實作已完成。
- `$speckit-analyze`: non-destructively check consistency across spec, plan, and tasks after task generation. Resolve meaningful conflicts or missing coverage before implementation. / 在產生工作清單後，以不修改文件的方式檢查 spec、plan、tasks 是否一致；實作前先處理重要衝突或缺漏。
- `$speckit-converge`: assess code against feature artifacts and append remaining implementation work to tasks. Use when implementation appears complete but code/spec comparison finds gaps. / 比對程式碼與功能文件，將尚未完成的工作追加至 tasks；當看似完成但比對發現差距時使用。

### Artifact review gates / 文件審查關卡

Before planning, check that the specification has clear actors, user journeys, observable acceptance criteria, error cases, and security/privacy boundaries. Before generating tasks, check that the plan fits the constitution and identifies architecture, data, interfaces, and verification. Before implementation, check task scope, ordering, dependencies, and test evidence. Keep the spec focused on **what and why**, the plan on **how**, and tasks on **the work and its proof**.

計畫前，確認規格描述清楚角色、使用流程、可觀察的驗收條件、錯誤情境及安全/隱私界線。產生工作清單前，確認計畫符合 constitution，並說明架構、資料、介面及驗證方式。實作前，確認工作範圍、順序、相依關係和測試證據。spec 聚焦**要做什麼及為什麼**，plan 說明**如何設計**，tasks 則列出**要做的工作及完成證據**。

## 4. How Spec Kit was used in this application / 本應用程式的 Spec Kit 使用方式

### Initial application / 初始應用程式

The original feature in `specs/001-build-todo-app/` used the constitution to establish ASP.NET Core, EF Core migrations, JWT and role rules, password handling, logging, performance targets, shared page layout, and test-first expectations. `$speckit-specify` translated the to-do app request into user stories and acceptance criteria. `$speckit-plan` produced the technical plan, data model, API/page contracts, research, and quickstart. `$speckit-tasks` ordered implementation by foundation and user story. `$speckit-implement` then built the application, tests, migrations, and supporting artifacts task by task.

原始功能文件位於 `specs/001-build-todo-app/`。constitution 訂立 ASP.NET Core、EF Core migrations、JWT/角色規則、密碼處理、日誌、效能目標、共用頁面版型及測試先行要求。`$speckit-specify` 將待辦清單需求整理為 user stories 和驗收條件；`$speckit-plan` 產生技術計畫、資料模型、API/頁面契約、研究及 quickstart；`$speckit-tasks` 依基礎工作和 user story 排序；`$speckit-implement` 再逐項建置應用程式、測試、migration 和支援文件。

### Gallery-inspired UI feature / Gallery 風格 UI 功能

`specs/002-gallery-inspired-ui/` demonstrates the same cycle for a constrained visual refresh. The spec requests the gallery-inspired business-app look; the plan and UI contract preserve Razor Pages, routes, authentication, authorization, and existing behavior without adding DevExtreme. Tasks group shared shell, task workspace, account/admin presentation, and cross-cutting verification. Browser cases were added before the corresponding view changes, and the run report and screenshots are stored under `artifacts/e2e/002-gallery-inspired-ui/`.

`specs/002-gallery-inspired-ui/` 展示了如何用相同流程完成範圍明確的視覺改版。規格要求參考 gallery 的商務應用程式外觀；計畫和 UI 契約保留 Razor Pages、路由、驗證、授權和既有行為，不新增 DevExtreme。工作清單分為共用外框、待辦工作區、帳戶/管理頁面及整體驗證。對應頁面修改前先加入瀏覽器案例，執行報告和截圖存放於 `artifacts/e2e/002-gallery-inspired-ui/`。

## 5. E2E design and execution / E2E 設計與執行

The canonical browser case catalog is [`specs/001-build-todo-app/e2e-testing.md`](../specs/001-build-todo-app/e2e-testing.md). It currently contains TC-001 through TC-012. Each case defines setup, steps, expected result, and screenshot evidence. UI-feature quickstarts can narrow the relevant cases for a change, but do not silently skip applicable scenarios.

瀏覽器案例的主要清單為 [`specs/001-build-todo-app/e2e-testing.md`](../specs/001-build-todo-app/e2e-testing.md)，目前包含 TC-001 至 TC-012。每個案例都定義前置條件、步驟、預期結果和截圖證據。UI 功能的 quickstart 可指出該次修改相關案例，但不可默默略過適用案例。

### Designing a useful E2E case / 設計有效的 E2E 案例

1. Start with an externally visible user outcome, not an internal method or implementation detail. / 從使用者可觀察的結果出發，不以內部方法或實作細節作為案例目標。
2. State required role, account/data setup, route, actions, and expected result. Keep setup repeatable. / 說明角色、帳號/資料前置條件、路由、操作和預期結果；前置資料應可重複建立。
3. Cover success, validation/error, access boundaries, and important responsive/keyboard states where the feature changes them. / 依功能涵蓋成功、驗證/錯誤、權限邊界，以及受影響的響應式/鍵盤操作狀態。
4. Use synthetic local data and a unique run identifier. Avoid production data and personal information. / 使用本機合成資料和每次執行唯一識別碼；避免正式環境資料和個人資訊。
5. Give each case a stable ID (`TC-###`) and an explicit evidence point. / 為每個案例指定固定 ID（`TC-###`）和明確的截圖時機。

### Running browser cases / 執行瀏覽器案例

1. Read the full applicable E2E document and the local quickstart. Identify every applicable case and any prerequisite accounts. / 閱讀完整 E2E 文件及本機 quickstart，列出全部適用案例與所需帳號。
2. Start the app using the documented Development profile and verify its actual HTTP URL. Use only the local development database and synthetic data. / 依文件使用 Development 設定啟動應用程式，確認實際 HTTP URL；只使用本機開發資料庫與合成資料。
3. Confirm Playwright MCP tools are available in the current Codex session. If unavailable, report the connection/setup issue; do not silently substitute a different browser automation tool. / 確認目前 Codex session 能使用 Playwright MCP 工具。若工具不可用，記錄連線/設定問題，不可默默改用其他瀏覽器自動化工具。
4. Invoke `$e2e-testing`. Follow `.agents/skills/e2e-testing/SKILL.md`: run every applicable case, inspect its expected state, capture a screenshot for each executed case (including failures), and record pass/fail/blocked/not run with reasons. / 呼叫 `$e2e-testing`，遵循 `.agents/skills/e2e-testing/SKILL.md`：執行每個適用案例、檢查預期狀態、每個已執行案例（包括失敗）都截圖，並記錄 passed/failed/blocked/not run 和原因。
5. Save screenshots and `results.md` in a new directory such as `artifacts/e2e/<feature>/<run-id>/`. Include run time, browser, base URL, statuses, and evidence links. Never include passwords, tokens, or private task content. / 將截圖和 `results.md` 存至新的目錄，例如 `artifacts/e2e/<feature>/<run-id>/`。記錄執行時間、瀏覽器、Base URL、狀態和證據連結；不可放入密碼、token 或私人待辦內容。

Report each scenario independently. Mark a case **blocked** when a genuine prerequisite prevents execution; mark it **not run** when it was outside scope or intentionally deferred, and explain why. Do not call a case passed without observing its expected result. For the 60-minute session-expiry case, use a supported controlled-expiry setup if available; otherwise document it as blocked instead of claiming an unexpired session proves expiry behavior.

逐案獨立記錄。若必要前置條件確實無法滿足，標記 **blocked**；若該案例不在範圍內或刻意延後，標記 **not run** 並說明原因。沒有觀察到預期結果就不可標示 passed。60 分鐘工作階段逾期案例若沒有可用的受控過期設定，應記錄為 blocked，不可用尚未過期的 session 冒充驗證。

## 6. MCP tools in this repository / 本 repository 的 MCP 工具

MCP (Model Context Protocol) connects Codex to external tool providers. This project configures a `playwright` MCP server in `.codex/config.toml`, launched through `npx -y @playwright/mcp@latest`, with startup and tool timeouts. Codex must have the Playwright MCP integration enabled and its browser tools present in the active session before browser E2E can run. The project configuration is the server launch recipe; it does not itself prove that a given session connected successfully.

MCP（Model Context Protocol）用來連接 Codex 與外部工具提供者。本專案在 `.codex/config.toml` 設定 `playwright` MCP server，透過 `npx -y @playwright/mcp@latest` 啟動，並設定啟動和工具逾時。執行瀏覽器 E2E 前，Codex 必須已啟用 Playwright MCP 整合，且目前 session 的工具清單中確實出現瀏覽器工具。專案設定只是 server 啟動方式，不能單獨證明某個 session 已成功連線。

This repository does not declare a Mermaid MCP server. Mermaid diagrams are maintained as standard fenced Mermaid blocks in Markdown and rendered by compatible Markdown viewers. The browser MCP and Mermaid source documentation serve different purposes.

本 repository 沒有宣告 Mermaid MCP server。Mermaid 圖以標準 Mermaid fenced code block 寫在 Markdown 中，再由相容的 Markdown 檢視器渲染。瀏覽器 MCP 與 Mermaid 文件各自負責不同用途。

## 7. Application checks and local development / 應用程式驗證與本機開發

Spec Kit commands create and maintain design/implementation artifacts; they do not replace application build, automated tests, load checks, or browser E2E. Use the commands documented in [`README.md`](../README.md) and the feature quickstarts for .NET restore/build/test/run, EF migrations, and performance validation. Choose checks that match the change and follow the constitution's test-first requirements for behavior changes.

Spec Kit 命令負責建立和維護設計/實作文件，不會取代應用程式建置、自動化測試、負載檢查或瀏覽器 E2E。請使用 [`README.md`](../README.md) 及功能 quickstart 中的 .NET restore/build/test/run、EF migration 和效能驗證命令。依修改內容選擇驗證方式；行為變更遵循 constitution 的測試先行規定。

For normal local UI work, use the documented Development HTTP launch profile on localhost. Supply a randomly generated JWT signing key through the current process environment or local user-secrets as described by the setup guide; keep it out of tracked files and logs. Local HTTP is for development only; production requires HTTPS. Use a separate/local SQLite database and do not use the E2E test account outside the documented local database.

一般本機 UI 開發使用文件所述的 Development HTTP localhost profile。依 setup guide，透過目前程序環境或本機 user-secrets 提供隨機產生的 JWT signing key；不要將它放入 Git 追蹤檔案或日誌。本機 HTTP 僅供開發，正式環境必須使用 HTTPS。使用獨立/本機 SQLite 資料庫，E2E 測試帳號僅限文件所述的本機資料庫。

## 8. Practical workflow for a new feature / 新功能的實務流程

1. Read the constitution, existing feature docs, current implementation, and relevant E2E cases. / 閱讀 constitution、既有功能文件、目前實作及相關 E2E 案例。
2. Run `$speckit-specify` with the requested behavior and constraints; review and refine `spec.md`. / 使用 `$speckit-specify` 輸入需求和限制，審閱並修正 `spec.md`。
3. Resolve important unknowns with `$speckit-clarify` when useful. / 有重要未明事項時，視需要使用 `$speckit-clarify`。
4. Run `$speckit-plan`; review architecture, contracts, data changes, security, and verification. / 執行 `$speckit-plan`，檢查架構、契約、資料變更、安全和驗證方式。
5. Run `$speckit-tasks`; optionally use `$speckit-analyze` to find artifact mismatches, then correct them. / 執行 `$speckit-tasks`；可再用 `$speckit-analyze` 找出文件矛盾並修正。
6. Add or update automated and browser acceptance coverage before behavior/UI implementation, consistent with the constitution and E2E guide. / 依 constitution 和 E2E guide，在行為/UI 實作前新增或更新自動化及瀏覽器驗收案例。
7. Run `$speckit-implement`; inspect changes and task completion evidence. / 執行 `$speckit-implement`，檢查修改及工作完成證據。
8. Run relevant .NET checks, then `$e2e-testing` for browser-visible changes; save a new results folder. / 執行相關 .NET 驗證；若有瀏覽器可見變更，再執行 `$e2e-testing` 並建立新的結果目錄。
9. If code still falls short of spec/plan/tasks, use `$speckit-converge` to identify and add remaining work, then implement and verify it. / 若程式仍未符合 spec/plan/tasks，使用 `$speckit-converge` 找出並加入剩餘工作，再完成實作和驗證。

