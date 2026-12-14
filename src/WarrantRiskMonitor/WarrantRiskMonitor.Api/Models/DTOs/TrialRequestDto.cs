namespace WarrantRiskMonitor.Api.Models.DTOs;

public class TrialRequestDto
{
    /// <summary>
    /// 權證代碼
    /// </summary>
    public string WarrantId { get; set; } = string.Empty;

    /// <summary>
    /// 標的股價
    /// </summary>
    public decimal MarketPrice { get; set; }
}
