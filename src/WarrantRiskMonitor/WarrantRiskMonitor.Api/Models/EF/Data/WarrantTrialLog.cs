namespace WarrantRiskMonitor.Api.Models.EF.Data;

public class WarrantTrialLog
{
    public int LogId { get; set; }
    public string WarrantId { get; set; } = string.Empty;
    public decimal MarketPrice { get; set; }
    public decimal TheoryPrice { get; set; }
    public decimal HedgeQty { get; set; }
    public DateTime CreatedTime { get; set; }
}
