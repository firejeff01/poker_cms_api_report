using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.DTOs.PlayerTradeLog
{
    public class Filter : IGaAgentReportFilter, ISummaryFilter
    {
        public int? GaId { get; set; }

        public int? AgentId { get; set; }

        //public int? Cause { get; set; } // 修改為可空類型

        public string? Search { get; set; }

        public DateTime StartDateTime { get; set; }

        public DateTime EndDateTime { get; set; }

        public GoldCause? GoldCause { get; set; }

        public GoldType? GoldType { get; set; }

        /// <summary>
        /// 有設定分頁預設值
        /// </summary>
        public SortDTO SortDTO { get; set; } = new SortDTO();

        public QueryDateMode? DateMode { get; set; }

    }
}