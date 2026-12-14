namespace WarrantRiskMonitor.Api.Models.EF.Data;

public class WarrantTrialLog
{
    /// <summary>
    /// PK
    /// </summary>
    public int LogId { get; set; }

    /// <summary>
    /// 關聯之權證代碼
    /// </summary>
    public string WarrantId { get; set; } = string.Empty;

    /// <summary>
    /// 試算時輸入的標的股價
    /// </summary>
    public decimal MarketPrice { get; set; }

    /// <summary>
    /// 計算出之理論價值
    /// </summary>
    public decimal TheoryPrice { get; set; }

    /// <summary>
    /// 建議避險張數
    /// </summary>
    public decimal HedgeQty { get; set; }


    public DateTime CreatedTime { get; set; }
}
