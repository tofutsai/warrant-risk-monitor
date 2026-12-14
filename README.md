# warrant-risk-monitor
## 資料庫建置與初始化 (Database Setup)

本專案使用 **SQL Server LocalDB** (`(localdb)\MSSQLLocalDB`)，資料庫名稱為 `WarrantRiskMonitorDb`。所有建表與初始化腳本皆存放於 `Database/` 目錄下：

### 執行順序
請透過 Visual Studio 的 **SQL Server 物件總管** 或 **SSMS** 依序執行以下腳本：

1. **`Database/01_CreateTables.sql`**：建立核心資料表與關聯約束
   * `dbo.Warrant_Master`（權證基本檔）：儲存權證代碼（PK）、履約價格、行使比例、權證類型（`CALL`/`PUT`）與庫存張數，並透過 `CHECK` 約束確保商業邏輯與數值合法性。
   * `dbo.Warrant_Trial_Log`（試算日誌表）：記錄每次避險試算的標的市價、理論價值、建議避險張數與存檔時間，並建立外鍵（FK）關聯至 `Warrant_Master`。
2. **`Database/02_SeedData.sql`**：寫入初始化測試資料
   * 產生 800 筆權證模擬資料（03001P ～ 03800C，涵蓋 CALL 與 PUT 組合），腳本內建交易保護與重置邏輯，可重複執行。
   
## 後端架構與核心設計（.NET 8 Web API）

本專案採用職責分離（Separation of Concerns）分層架構，將 HTTP 路由處理、業務邏輯運算與資料存取解耦：

### 1. 核心業務層（`HedgingService`）與策略模式（Strategy Pattern）
* **核心計算公式**：
  * **理論價值（內含價值）**：
    * `CALL`: $\max(0,\ (\text{標的價} - \text{履約價}) \times \text{行使比例})$
    * `PUT`: $\max(0,\ (\text{履約價} - \text{標的價}) \times \text{行使比例})$
  * **Delta 簡化模型**：價內（ITM）=`0.8`、價平（ATM）=`0.5`、價外（OTM）=`0.2`。
  * **建議避險張數**：$\text{庫存張數} \times \text{行使比例} \times \text{Delta}$。
* **精度與防禦性驗證**：
  * 採用 C# `decimal` 型別與 `MidpointRounding.AwayFromZero` 進位，確保金額與張數精準對應資料庫 `DECIMAL` 欄位。
  * 執行試算與存檔前皆檢核標的股價（`MarketPrice > 0`），輸入 `<= 0` 時直接拋出例外並回傳 `400 Bad Request`，禁止無效數據寫入資料庫。
  * **輸入最小化與後端重算機制**：存檔端點（`POST /api/hedging/trials`）僅接收原始輸入參數（`WarrantId` 與 `MarketPrice`），
  * 不接受前端傳入任何試算結果；所有衍生數值（理論價值、Delta 與避險張數）皆由後端依據資料庫最新參數重新運算後寫入，確保數據與定價公式 100% 一致。

### 2. 統一回應格式（`ApiResponse<T>`）
所有 API 端點皆回傳統一的標準信封結構，便於 WinForm 前端統一進行反序列化與提示訊息處理：

```json
{
  "success": true,
  "message": "試算完成",
  "data": { }
}
```