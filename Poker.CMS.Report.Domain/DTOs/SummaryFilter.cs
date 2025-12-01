using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.DTOs
{
    public class SummaryFilter : ISummaryFilter
    {
        public DateTime EndDateTime { get; set; }
        public DateTime StartDateTime { get; set; }

        public int? GaId { get; set; }

        public int? AgentId { get; set; }

        public QueryDateMode? DateMode { get; set; }
    }
}
