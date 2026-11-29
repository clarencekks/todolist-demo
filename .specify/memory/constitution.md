<!--
Sync Impact Report
- Version change: 1.0.0 -> 1.1.0 (material expansion of mandatory TDD guidance).
- Modified principles:
  - IV. 分層程式碼與測試先行 -> IV. 分層程式碼與測試先行 (expanded TDD criteria).
- Added sections: none.
- Removed sections: none.
- Follow-up TODO: clarify how the initial JWT issuance endpoint satisfies the existing rule
  that every API requires a Bearer Token.
-->

# Todolist Demo Constitution

## Core Principles

### I. ASP.NET Core 與 API 契約

後端 MUST 使用 ASP.NET Core 10。資料存取 MUST 使用 Entity Framework Core，
並以 Code First migration 管理資料庫 Schema；Schema 變更 MUST 有可追溯的 migration。
所有 API MUST 透過 OpenAPI/Swagger 文件化，且文件 MUST 與實際請求、回應及授權要求一致。
這些規則確保資料結構與 API 契約可追蹤、可驗證。

### II. 身分驗證與傳輸安全

前台與後台 MUST 使用同一套自建 JWT 驗證機制。Token MUST 包含 Role 宣告，
以區分管理員與會員權限；有效期 MUST 為 60 分鐘，且 MUST NOT 自動續期。
所有 API MUST 驗證 Bearer Token；未授權請求 MUST 回傳 HTTP 401。
密碼 MUST 以 bcrypt 雜湊後儲存，MUST NOT 儲存明文密碼；所有傳輸 MUST 使用 HTTPS。
這些要求避免未經授權的存取及憑證洩漏。

### III. 效能與一致的頁面佈局

每個 API 的回應時間 MUST 在 500 ms 以內；驗收時 MUST 記錄測試環境、負載、
資料量及量測結果，使此限制可重現。頁面 MUST 使用共用 Layout 頁面，
共用結構與資源 MUST 集中管理，避免各頁重複實作或渲染。
此原則讓效能要求可檢驗，並維持一致的使用介面。

### IV. 分層程式碼與測試先行

C# 程式碼 MUST 遵循 Microsoft C# 編碼慣例。商業邏輯 MUST 封裝於 PageModel
或 Service 層，MUST NOT 寫在 cshtml。新增功能、修正缺陷及修改既有行為
MUST 採用 TDD：先依預期行為撰寫測試，確認測試因目標行為尚未實作而失敗；
再撰寫使測試通過的最小程式碼；最後重構並重新執行相關測試。
分層與測試先行使行為變更可驗證，並降低頁面與業務規則的耦合。

### V. 稽核與結構化日誌

系統操作日誌 MUST 保留至少 90 天。刪除與狀態變更等敏感操作 MUST 記錄
操作人員與時間戳。應用程式 MUST 使用 ASP.NET Core 內建 ILogger 介面
產生結構化日誌；MUST NOT 使用 Console.WriteLine 或自行實作 Log 機制。
可追溯的日誌是稽核與故障排查的必要條件。

## 技術與運作約束

- 日誌等級 MUST 依事件性質選用：Information 用於一般操作流程；Warning
  用於異常但不影響運作的事件；Error 用於需人工介入的錯誤；Critical 用於
  系統無法繼續運作的嚴重錯誤。
- Logging Provider MUST 依環境切換：開發環境使用 Console Provider；正式環境
  整合 Application Insights 或其他正式環境 Provider。程式碼仍 MUST 透過
  ILogger 寫入日誌。
- 敏感操作的稽核紀錄 MUST 能辨識操作人員與發生時間，且 MUST 納入至少
  90 天的保留政策。

## 開發流程與品質關卡

- 每項行為變更 MUST 先定義可觀察的輸入、預期輸出或副作用及失敗情境，
  再撰寫對應的測試；測試 MUST 驗證外部可觀察行為，不得只複製實作細節。
- 在修改正式程式碼前，MUST 執行新增測試並確認它因預期行為缺失而失敗。
  編譯錯誤、測試設定錯誤或不相關的失敗 MUST 先修正，不得視為 TDD 的紅燈。
- 實作 MUST 以通過當前失敗測試所需的最小變更為限。綠燈後方可重構；
  重構 MUST 保持行為不變，且 MUST 重新執行相關測試。
- Service 與 PageModel 的業務規則 MUST 有自動化行為測試。涉及 API 契約、
  JWT/Role 授權或 EF Core 持久化邊界的行為變更 MUST 有對應的整合測試。
  修正缺陷 MUST 先加入可重現該缺陷的回歸測試。
- 變更審查 MUST 能核對紅燈原因、綠燈結果及重構後的相關測試結果。
  僅修改文件、註解或格式且未改變行為時，可不新增測試；若修改可能影響
  執行結果，仍 MUST 遵守上述 TDD 流程。
- API 變更 MUST 同步更新 OpenAPI/Swagger 文件，並驗證 Bearer Token、Role
  權限及未授權回應。Schema 變更 MUST 附上對應的 Code First migration。
- 變更審查 MUST 檢查程式碼慣例、cshtml 與商業邏輯分層、HTTPS、密碼儲存、
  日誌與稽核要求；涉及 API 的變更 MUST 提供 500 ms 回應時間的量測證據。

## Governance

本憲章優先於專案其他開發慣例。修訂 MUST 以文字說明變更理由、受影響原則、
相容性影響及必要的遷移方式，並經專案負責人審核後生效。每次功能規格、
實作計畫與程式碼審查 MUST 檢查對本憲章的遵循；例外 MUST 記錄理由、範圍
及核准者。

版本採用 MAJOR.MINOR.PATCH：移除原則或不相容地重定義規則時增加 MAJOR；
新增原則、章節或實質擴充指引時增加 MINOR；僅澄清文字且不改變要求時增加
PATCH。每次修訂 MUST 更新版本與 Last Amended 日期；Ratified 日期保留首次
採納日期。

**Version**: 1.1.0 | **Ratified**: 2026-11-29 | **Last Amended**: 2026-11-29
