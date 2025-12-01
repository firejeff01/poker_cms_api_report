using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.DTOs.StoreTradeLog
{
    public class SummaryData : ISummaryData
    {
        public long GoldAmount { get; set; }
        public long GaSplitGoldAmount { get; set; }
        public long AgentSplitGoldAmount { get; set; }
    }
}
