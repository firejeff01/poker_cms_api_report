using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.DTOs.CupPlayerProfit
{
    public class Filter : IReportFilter, ISummaryFilter, IGaAgentReportFilter
    {
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public QueryDateMode? DateMode { get; set; }
        public int? GaId { get; set; }
        public int? AgentId { get; set; }
        public string? Account { get; set; }
        public int? CupRuleId { get; set; }
        public CupServerId? ServerId { get; set; }
        public CupType? Type { get; set; }
        public string? Search { get; set; }

        public SortDTO SortDTO { get; set; } = new SortDTO();
    }
}


