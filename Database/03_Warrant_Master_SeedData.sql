USE [WarrantRiskMonitorDb];
GO

SET NOCOUNT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- 清除舊資料，確保可重複執行
    DELETE FROM dbo.Warrant_Trial_Log;
    DELETE FROM dbo.Warrant_Master;
    DBCC CHECKIDENT ('dbo.Warrant_Trial_Log', RESEED, 0);

    DECLARE @i INT = 1;
    DECLARE @Type VARCHAR(4);
    DECLARE @Id VARCHAR(10);
    DECLARE @Strike DECIMAL(18, 4);
    DECLARE @Ratio DECIMAL(18, 4);
    DECLARE @Qty INT;

    WHILE @i <= 800
    BEGIN
        SET @Type = CASE WHEN (@i % 3) = 1 THEN 'PUT' ELSE 'CALL' END;
        SET @Id = '03' + RIGHT('000' + CAST(@i AS VARCHAR(3)), 3)
                  + CASE WHEN @Type = 'PUT' THEN 'P' ELSE 'C' END;
        SET @Strike = CAST(ROUND(50.0 + ((@i * 37) % 1150) + ((@i % 10) * 0.5), 2) AS DECIMAL(18, 4));
        SET @Ratio = CASE (@i % 4)
                         WHEN 0 THEN 0.0500
                         WHEN 1 THEN 0.1000
                         WHEN 2 THEN 0.2000
                         ELSE        0.5000
                     END;
        SET @Qty = 100 + (((@i * 29) % 491) * 10);

        INSERT INTO dbo.Warrant_Master (Warrant_ID, Strike_Price, Conversion_Ratio, Warrant_Type, Position_Qty)
        VALUES (@Id, @Strike, @Ratio, @Type, @Qty);

        SET @i += 1;
    END

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO