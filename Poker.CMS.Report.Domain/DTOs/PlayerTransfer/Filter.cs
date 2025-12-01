using MongoDB.Bson;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.DTOs.PlayerTransfer
{
    public class Filter : IGaAgentReportFilter, ISummaryFilter, IExcelFilter
    {
        public new QueryDateMode? DateMode { get; set; }
        public new DateTime StartDateTime { get; set; }
        public new DateTime EndDateTime { get; set; }
        public List<ObjectId> ExcelIdList { get; set; }

        public string? Search { get; set; }

        public int? GaId { get; set; }

        public int? AgentId { get; set; }

        #region 排序分頁

        public SortDTO SortDTO { get; set; } = new SortDTO();

        #endregion 排序分頁
    }
}