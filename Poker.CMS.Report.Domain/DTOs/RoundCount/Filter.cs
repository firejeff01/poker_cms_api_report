using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.DTOs.RoundCount
{
    public class Filter : ISummaryFilter
    {
        public DateTime EndDateTime { get; set; }
        public DateTime StartDateTime { get; set; }

        public int? GaId { get; set; }

        public int? AgentId { get; set; }

        public QueryDateMode? DateMode { get; set; }
    }
}
