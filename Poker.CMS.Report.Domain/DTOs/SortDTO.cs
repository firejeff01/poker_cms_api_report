using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.DTOs
{
    public class SortDTO: ISortable
    {
        public string? Sort { get; set; }
        public SortDir SortDir { get; set; }
        public int Start { get; set; } = 0; // 預設值
        public int Length { get; set; } = 25; // 預設值
    }
}
