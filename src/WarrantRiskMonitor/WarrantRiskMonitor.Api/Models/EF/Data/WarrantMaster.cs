namespace WarrantRiskMonitor.Api.Models.EF.Data;

public class WarrantMaster
{
    /// <summary>
    /// 權證代碼
    /// </summary>
    public string WarrantId { get; set; } = string.Empty;

    /// <summary>
    /// 履約價格 (執行價)
    /// </summary>
    public decimal StrikePrice { get; set; }

    /// <summary>
    /// 行使比例 (例: 0.1 代表 10 換 1)
    /// </summary>
    public decimal ConversionRatio { get; set; }

    /// <summary>
    /// 類型 (CALL / PUT)
    /// </summary>
    public string WarrantType { get; set; } = string.Empty;

    /// <summary>
    /// 庫存張數 (發行商持有部位)
    /// </summary>
    public int PositionQty { get; set; }
}
