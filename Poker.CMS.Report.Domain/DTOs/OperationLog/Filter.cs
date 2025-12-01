using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.DTOs.OperationLog
{
    public class Filter : IReportFilter
    {
        public new QueryDateMode? DateMode { get; set; }
        public new DateTime StartDateTime { get; set; }
        public new DateTime EndDateTime { get; set; }

        public string? Module { get; set; }

        public string? CreateUserName { get; set; }

        public OperationLogAction? Action { get; set; }

        #region 排序分頁

        public SortDTO SortDTO { get; set; } = new SortDTO();

        #endregion 排序分頁
    }
}