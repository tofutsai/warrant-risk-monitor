namespace WarrantRiskMonitor.Api.Models.EF.Data;

public class WarrantMaster
{
    public string WarrantId { get; set; } = string.Empty;
    public decimal StrikePrice { get; set; }
    public decimal ConversionRatio { get; set; }
    public string WarrantType { get; set; } = string.Empty;
    public int PositionQty { get; set; }
}
