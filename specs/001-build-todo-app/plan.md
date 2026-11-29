# Implementation Plan: 待辦清單應用程式

**Branch**: `main`（目前 Git 分支；setup 回傳的 `001-build-todo-app` 是功能識別） | **Date**: 2026-11-29 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `specs/001-build-todo-app/spec.md`

## Summary

建立單一 ASP.NET Core 10 應用，讓會員註冊、登入、管理自己的待辦事項，並讓管理員
只查看彙總數字。Razor Pages 提供共用版型與表單流程；受保護的 `/api` 路由提供
OpenAPI 契約。PageModel 與 API 共用 Service，資料由 EF Core Code First 管理，
狀態變更與刪除保留稽核紀錄。註冊與首次登入採非 API 頁面表單，
因此所有 API 都能維持 Bearer Token 驗證要求。

## Technical Context

**Language/Version**: C# / .NET 10（ASP.NET Core 10）

**Primary Dependencies**: ASP.NET Core Razor Pages、JWT Bearer authentication、
EF Core 10 SQLite provider、Microsoft.AspNetCore.OpenApi、Swagger UI、
BCrypt.Net-Next、Application Insights logging provider（正式環境）

**Storage**: SQLite 單一持久化資料庫檔；EF Core Code First migration；正式環境
備份資料庫並以有持久性的日誌服務保留至少 90 天

**Testing**: xUnit 單元測試；WebApplicationFactory 整合測試；整合測試使用 SQLite
而非 EF InMemory；每項行為變更保存紅燈、綠燈與重構後的結果

**Target Platform**: 支援 .NET 10 的單一伺服器執行環境；開發可在 Windows 執行；
部署端必須提供 HTTPS 與持久化資料磁碟

**Project Type**: 單一 Web 應用，內含 Razor Pages 與受保護的 HTTP API

**Performance Goals**: 每個 API 回應在 500 ms 內；至少 95% 的使用者清單與事項操作
在 2 秒內顯示結果。驗收負載為 20 個並行使用者、100 個帳號、每帳號最多
500 筆事項，預熱後連續量測 10 分鐘

**Constraints**: 所有 API 驗證 Bearer Token；JWT 含 Role 且 60 分鐘到期、
不自動續期；所有傳輸 HTTPS；密碼 bcrypt；刪除與狀態變更可稽核；
操作及應用程式日誌至少保留 90 天；商業邏輯不得放在 cshtml

**Scale/Scope**: 第一版單一節點；會員個人待辦、管理員彙總概況；
不含分享、提醒、附件、重複事項與跨節點部署

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| 憲章原則                    | 研究前檢查                                                                     | 設計後檢查                                                                                 |
| --------------------------- | ------------------------------------------------------------------------------ | ------------------------------------------------------------------------------------------ |
| I. ASP.NET Core 與 API 契約 | PASS：指定 ASP.NET Core 10、EF Core Code First、OpenAPI                        | PASS：[openapi.yaml](contracts/openapi.yaml) 描述所有規劃 API；migration 納入資料模型與驗證 |
| II. 身分驗證與傳輸安全      | PASS：登入是非 API 頁面；所有 API 要求 Bearer；JWT、Role、bcrypt、HTTPS 已列入 | PASS：頁面與 API 使用同一 JWT 驗證規則；API 缺少、過期或錯誤角色的憑證回 401               |
| III. 效能與一致的頁面佈局   | PASS：定義 500 ms 驗收負載與共用 Layout                                        | PASS：資料模型有清單索引；[quickstart.md](quickstart.md) 定義量測與版型檢查                 |
| IV. 分層程式碼與測試先行    | PASS：PageModel/Service 分層及紅綠重構流程列入                                 | PASS：單元與整合測試涵蓋 Service、頁面、API、JWT/Role、EF Core 與稽核                      |
| V. 稽核與結構化日誌         | PASS：`ILogger`、環境 Provider、90 天保留與敏感操作紀錄列入                  | PASS：[data-model.md](data-model.md) 定義 AuditEvent，正式環境用持久化 Provider             |

**Gate verdict**: 研究前與設計後均通過；無需憲章例外。生產環境的持久化日誌
設定及 90 天保留政策須在部署前驗證。Microsoft 對自建 JWT 的安全建議與憲章
不同，此限制與補強措施已記錄於 [research.md](research.md)。

## Project Structure

### Documentation (this feature)

```text
specs/001-build-todo-app/
├── spec.md
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── checklists/requirements.md
├── contracts/openapi.yaml
└── contracts/pages.md
```

`tasks.md` 由後續 `$speckit-tasks` 產生，不屬於本次計畫產物。

### Source Code (repository root)

以下為實作階段預定建立的目錄，目前尚無應用程式碼。

```text
Todolist.slnx
.config/dotnet-tools.json
src/Todolist.Web/
├── Program.cs
├── Todolist.Web.csproj
├── Pages/
│   ├── Account/
│   ├── Tasks/
│   ├── Admin/
│   └── Shared/_Layout.cshtml
├── Api/
├── Application/Services/
├── Domain/
├── Infrastructure/
│   ├── AppDbContext.cs
│   └── Migrations/
└── Security/
tests/
├── Todolist.UnitTests/
└── Todolist.IntegrationTests/
```

**Structure Decision**: 單一 Web 專案讓頁面與 API 共用 Service、驗證規則及資料模型，
避免在第一版維護兩套服務。PageModel 只處理輸入與畫面狀態，Service 持有業務規則，
Infrastructure 管理 EF Core 與外部 Provider。API 僅接受 Bearer Header；
頁面可從安全 Cookie 讀取同一 JWT，不將它暴露給 JavaScript。

## Design decisions and verification

- [research.md](research.md) 記錄登入啟動流程、角色狀態碼、SQLite、日誌、測試
  與效能負載的決策及替代方案。
- [data-model.md](data-model.md) 定義 User、TodoItem、AuditEvent、索引、驗證及
  狀態轉移。每次刪除或狀態變更與稽核寫入必須在同一交易內完成。
- [contracts/openapi.yaml](contracts/openapi.yaml) 定義會員任務 API 及管理員彙總 API；
  [contracts/pages.md](contracts/pages.md) 定義註冊、登入、待辦與管理頁面流程。
- [quickstart.md](quickstart.md) 列出環境準備、執行命令、端到端案例、
  自動化測試與效能驗收方式。此環境目前沒有 `dotnet` 命令，尚未執行建置或測試。
