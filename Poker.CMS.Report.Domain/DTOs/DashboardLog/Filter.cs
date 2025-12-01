using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Domain.DTOs.DashboardLog
{
    public class Filter
    {
        public DateTime EndDateTime { get; set; }
        public DateTime StartDateTime { get; set; }
        public int? GaId { get; set; }
        public int? AgentId { get; set; }
        public QueryDateMode? DateMode { get; set; }
    }
}
