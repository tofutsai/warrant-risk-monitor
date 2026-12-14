namespace WarrantRiskMonitor.WinForm.Models
{
    public class WarrantDetailDto
    {
        public string WarrantId { get; set; }
        public decimal StrikePrice { get; set; }
        public decimal ConversionRatio { get; set; }
        public string WarrantType { get; set; }
        public int PositionQty { get; set; }
    }
}
