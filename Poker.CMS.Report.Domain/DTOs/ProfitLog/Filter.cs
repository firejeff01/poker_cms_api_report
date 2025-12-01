using MongoDB.Bson;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.DTOs.ProfitLog
{
    public class Filter : ISummaryFilter, IGaAgentReportFilter, IExcelFilter
    {
        public DateTime EndDateTime { get; set; }
        public DateTime StartDateTime { get; set; }
        public int? GaId { get; set; }
        public int? AgentId { get; set; }
        public new QueryDateMode? DateMode { get; set; }
        public SortDTO SortDTO { get; set; } = new SortDTO();
        public ObjectId? Id { get; set; }
        public List<ObjectId> ExcelIdList { get; set; } = new List<ObjectId>();
        public string? Search { get; set; }
    }
}
