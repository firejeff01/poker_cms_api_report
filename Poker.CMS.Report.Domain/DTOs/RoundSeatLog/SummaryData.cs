using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.DTOs.RoundSeatLog
{
    public class SummaryData: ISummaryData
    {
        public int PlayerCount { get; set; }

        public int RoundCount { get; set; }

        public long Contribution { get; set; }

        public long RakeGold { get; set; }

        public long GoldAdd { get; set; }
    }
}
