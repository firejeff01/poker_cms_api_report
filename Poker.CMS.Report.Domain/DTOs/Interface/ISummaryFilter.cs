using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Domain.DTOs.Interface
{
    /// <summary>
    /// 用來查詢彙總資料用的
    /// </summary>
    public interface ISummaryFilter
    {
        DateTime EndDateTime { get; set; }
        DateTime StartDateTime { get; set; }

        int? GaId { get; set; }

        int? AgentId { get; set; }

        QueryDateMode? DateMode { get; set; }
    }
}