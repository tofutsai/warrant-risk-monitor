using System.ComponentModel;

namespace WarrantRiskMonitor.WinForm.Models
{
    public class WarrantSummaryDto
    {
        [DisplayName("權證代碼")]
        public string WarrantId { get; set; }

        [DisplayName("類型")]
        public string WarrantType { get; set; }

        [DisplayName("履約價")]
        public decimal StrikePrice { get; set; }

        [DisplayName("行使比例")]
        public decimal ConversionRatio { get; set; }

        [DisplayName("庫存張數")]
        public int PositionQty { get; set; }
    }
}
