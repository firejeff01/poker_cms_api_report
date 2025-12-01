using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Domain.DTOs.Interface
{
    /// <summary>
    /// 用來查詢報表用的
    /// </summary>
    public interface IReportFilter : IReportSort
    {
        /// <summary>
        /// StartDateTime
        /// </summary>
        DateTime StartDateTime { get; set; }

        /// <summary>
        /// EndDateTime
        /// </summary>
        DateTime EndDateTime { get; set; }

        /// <summary>
        /// DateMode
        /// </summary>
        QueryDateMode? DateMode { get; set; }


    }
}