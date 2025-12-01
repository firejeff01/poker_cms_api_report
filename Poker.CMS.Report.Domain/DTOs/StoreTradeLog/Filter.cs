using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.DTOs.StoreTradeLog
{
    public class Filter : ISummaryFilter, IGaAgentReportFilter
    {
        public DateTime EndDateTime { get; set; }
        public DateTime StartDateTime { get; set; }
        public int? GaId { get; set; }
        public int? AgentId { get; set; }
        public QueryDateMode? DateMode { get; set; }
        public SortDTO SortDTO { get; set; }
        public string? Search { get; set; }
    }
}
