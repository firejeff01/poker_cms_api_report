using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Domain.DTOs.Interface
{
    public interface ISortable
    {
        /// <summary>
        /// 排序欄位
        /// </summary>

        string? Sort { get; set; }

        /// <summary>
        /// 排序方向 0:正向, 1:反向; 預設是 0(正向排序)
        /// </summary>
        SortDir SortDir { get; set; }

        /// <summary>
        /// 分頁的起點, 預設 0
        /// </summary>
        int Start { get; set; }

        /// <summary>
        /// 分頁筆數, 預設 10
        /// </summary>
        int Length { get; set; }
    }
}
