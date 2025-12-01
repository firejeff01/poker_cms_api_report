using MongoDB.Bson;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.DTOs.AgentProfit
{
    public class Filter : IGaAgentReportFilter, ISummaryFilter, IExcelFilter
    {
        public QueryDateMode? DateMode { get; set; }
        public DateTime EndDateTime { get; set; }
        public DateTime StartDateTime { get; set; }
        public List<ObjectId> ExcelIdList { get; set; }

        public int? AgentId { get; set; }
        public int? GaId { get; set; }
        public ObjectId? Id { get; set; }
        public string? IncomeType { get; set; }

        public string? Search { get; set; }

        public SortDTO SortDTO { get; set; } = new SortDTO();
    }
}