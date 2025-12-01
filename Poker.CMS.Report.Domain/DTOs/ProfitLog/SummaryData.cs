using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.DTOs.ProfitLog
{
    public class SummaryData : ISummaryData
    {
        public long ShopRevenue { get; set; }

        public long HostWithdrawal { get; set; }

        public long Deposit { get; set; }

        public long Withdrawal { get; set; }
    }
}
