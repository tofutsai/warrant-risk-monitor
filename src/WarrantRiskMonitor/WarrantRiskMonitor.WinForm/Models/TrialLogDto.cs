using System.ComponentModel;
using System;

namespace WarrantRiskMonitor.WinForm.Models
{
    public class TrialLogDto
    {
        [DisplayName("紀錄編號")]
        public int LogId { get; set; }

        [DisplayName("權證代碼")]
        public string WarrantId { get; set; }

        [DisplayName("試算標的股價")]
        public decimal MarketPrice { get; set; }

        [DisplayName("理論價值")]
        public decimal TheoryPrice { get; set; }

        [DisplayName("建議避險張數")]
        public decimal HedgeQty { get; set; }

        [DisplayName("存檔時間")]
        public DateTime CreatedTime { get; set; }
    }
}
