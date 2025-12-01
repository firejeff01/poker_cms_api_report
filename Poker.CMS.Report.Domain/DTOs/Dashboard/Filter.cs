using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.DTOs.Dashboard
{
    public class Filter : ISummaryFilter
    {
        public DateTime StartDateTime { get; set; } = DateTime.Today;
        public DateTime EndDateTime { get; set; } = DateTime.Now;
        public int? GaId { get; set; }
        public int? AgentId { get; set; }

        public QueryDateMode? DateMode { get; set; }
    }
}