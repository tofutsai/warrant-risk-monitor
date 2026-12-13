USE [WarrantRiskMonitorDb];
GO

-- ============================================================================
-- B. 試算日誌表 (Warrant_Trial_Log)
-- ============================================================================
IF OBJECT_ID(N'dbo.Warrant_Trial_Log', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Warrant_Trial_Log
    (
        Log_ID       INT IDENTITY(1,1) NOT NULL, -- PK, 自動編號
        Warrant_ID   VARCHAR(10)       NOT NULL, -- 關聯之權證代碼
        Market_Price DECIMAL(18, 4)    NOT NULL, -- 試算時輸入的標的股價
        Theory_Price DECIMAL(18, 4)    NOT NULL, -- 計算出之理論價值
        Hedge_Qty    DECIMAL(18, 2)    NOT NULL, -- 建議避險張數
        Created_Time DATETIME          NOT NULL CONSTRAINT DF_Warrant_Trial_Log_Created_Time DEFAULT (GETDATE()), -- 存檔時間

        CONSTRAINT PK_Warrant_Trial_Log PRIMARY KEY CLUSTERED (Log_ID ASC),
        CONSTRAINT FK_Warrant_Trial_Log_Warrant_Master FOREIGN KEY (Warrant_ID) REFERENCES dbo.Warrant_Master (Warrant_ID),
        CONSTRAINT CK_Warrant_Trial_Log_Market_Price CHECK (Market_Price > 0),
        CONSTRAINT CK_Warrant_Trial_Log_Theory_Price CHECK (Theory_Price >= 0)
    );
END
GO