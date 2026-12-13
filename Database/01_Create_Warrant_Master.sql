USE [WarrantRiskMonitorDb];
GO

-- ============================================================================
-- A. 權證基本檔 (Warrant_Master)
-- ============================================================================
IF OBJECT_ID(N'dbo.Warrant_Master', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Warrant_Master
    (
        Warrant_ID       VARCHAR(10)    NOT NULL, -- PK, 權證代碼 (如: 03001P)
        Strike_Price     DECIMAL(18, 4) NOT NULL, -- 履約價格 (執行價)
        Conversion_Ratio DECIMAL(18, 4) NOT NULL, -- 行使比例 (例: 0.1 代表 10 換 1)
        Warrant_Type     VARCHAR(4)     NOT NULL, -- 類型 (CALL / PUT)
        Position_Qty     INT            NOT NULL CONSTRAINT DF_Warrant_Master_Position_Qty DEFAULT (0), -- 庫存張數 (發行商持有部位)

        CONSTRAINT PK_Warrant_Master PRIMARY KEY CLUSTERED (Warrant_ID ASC),
        CONSTRAINT CK_Warrant_Master_Warrant_Type CHECK (Warrant_Type IN ('CALL', 'PUT')),
        CONSTRAINT CK_Warrant_Master_Strike_Price CHECK (Strike_Price > 0),
        CONSTRAINT CK_Warrant_Master_Conversion_Ratio CHECK (Conversion_Ratio > 0)
    );
END
GO