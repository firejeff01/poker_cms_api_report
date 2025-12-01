using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.DTOs.AgentProfit
{
    public class SummaryData : ISummaryData
    {
        public long AgentSplitGold { get; set; }

        public long IncomeGold { get; set; }

        public long GASplitGold { get; set; }

        public long SplitGold { get; set; }
    }
}