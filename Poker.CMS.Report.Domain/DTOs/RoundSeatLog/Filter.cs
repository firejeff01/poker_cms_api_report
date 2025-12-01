using MongoDB.Bson;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.DTOs.RoundSeatLog
{
    public class Filter : ISummaryFilter, IGaAgentReportFilter, IExcelFilter
    {
        public int? AgentId { get; set; }

        public string? AgentName { get; set; }

        public new long? ClientUid { get; set; }

        public string? Account { get; set; }

        public QueryDateMode? DateMode { get; set; }

        /// <summary>
        /// StartDateTime
        /// </summary>
        public DateTime StartDateTime { get; set; }

        /// <summary>
        /// EndDateTime
        /// </summary>
        public DateTime EndDateTime { get; set; }

        public int? GaId { get; set; }

        public ObjectId? Id { get; set; }

        public List<ObjectId> ExcelIdList { get; set; } = new List<ObjectId>();

        public string? RoundId { get; set; }

        public string? Search { get; set; }

        public ServerId? ServerId { get; set; }

        public SeaType? SeaType { get; set; }

        /// <summary>
        /// 有設定分頁預設值
        /// </summary>
        public SortDTO SortDTO { get; set; } = new SortDTO();

        public long? BetId { get; set; }
    }
}