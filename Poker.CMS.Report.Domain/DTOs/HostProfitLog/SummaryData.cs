using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.DTOs.HostProfitLog
{
    public class SummaryData : ISummaryData
    {
        public long RakeGold { get; set; }
        public long Commission { get; set; }
        public long Withdrawal { get; set; }
    }
}
