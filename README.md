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