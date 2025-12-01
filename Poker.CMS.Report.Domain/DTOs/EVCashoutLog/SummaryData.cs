using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.DTOs.EVCashoutLog
{
    public class SummaryData : ISummaryData
    {
        public long EvTotalAmount { get; set; }
        public long EvTotalBonus { get; set; }
        public int EvTotalCount { get; set; }
        public int EvAcceptCount { get; set; }
        public int EvRejectCount { get; set; }
    }
}
