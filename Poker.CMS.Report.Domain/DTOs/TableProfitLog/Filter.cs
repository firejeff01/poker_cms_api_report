using MongoDB.Bson;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.DTOs.TableProfitLog
{
    public class Filter : ISummaryFilter, IGaAgentReportFilter, IExcelFilter
    {
        public DateTime EndDateTime { get; set; }
        public DateTime StartDateTime { get; set; }
        public int? GaId { get; set; }
        public int? AgentId { get; set; }
        public QueryDateMode? DateMode { get; set; }
        public SortDTO SortDTO { get; set; }
        public string? Search { get; set; }
        public List<ObjectId> ExcelIdList { get; set; } = new List<ObjectId>();
        public int? IsPublic { get; set; }
        public ServerId? ServerId { get; set; }
        public SeaType? SeaType { get; set; }
        public int? RuleLv { get; set; }
    }
}
