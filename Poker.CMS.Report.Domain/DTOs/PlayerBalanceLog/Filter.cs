using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.DTOs.PlayerBalanceLog
{
    public class Filter : IDateTimeFilter
    {
        public new long ClientUid { get; set; }

        public new DateTime StartDateTime { get; set; } = DateTime.Today.AddDays(-30);

        public new DateTime EndDateTime { get; set; } = DateTime.Today.AddDays(1).AddSeconds(-1);

        public GoldCause? GoldCause { get; set; }

        public GoldType? GoldType { get; set; }

        public SortDTO SortDTO { get; set; } = new SortDTO();
    }
}