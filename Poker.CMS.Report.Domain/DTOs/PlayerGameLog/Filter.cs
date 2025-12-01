using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.DTOs.PlayerGameLog
{
    public class Filter : ISummaryFilter, IGaAgentReportFilter
    {
        public int? AgentId { get; set; }

        public string AgentName { get; set; }

        public long? ClientUid { get; set; }

        public QueryDateMode? DateMode { get; set; }

        public DateTime StartDateTime { get; set; }

        public DateTime EndDateTime { get; set; }

        public int? GaId { get; set; }

        /// <summary>
        /// 下載 Excel 時的查詢條件
        /// </summary>
        public List<long>? ClientUidList { get; set; }

        public SortDTO SortDTO { get; set; } = new SortDTO();

        public string Account { get; set; }
    }
}