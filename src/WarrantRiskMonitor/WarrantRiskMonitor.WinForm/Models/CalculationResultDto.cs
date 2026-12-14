namespace WarrantRiskMonitor.WinForm.Models
{
    public class CalculationResultDto
    {
        public string WarrantId { get; set; }
        public decimal MarketPrice { get; set; }
        public decimal StrikePrice { get; set; }
        public decimal ConversionRatio { get; set; }
        public string WarrantType { get; set; }
        public int PositionQty { get; set; }
        public decimal Delta { get; set; }
        public decimal TheoryPrice { get; set; }
        public decimal HedgeQty { get; set; }
    }
}
