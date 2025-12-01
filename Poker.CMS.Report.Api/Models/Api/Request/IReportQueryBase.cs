using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Api.Models.Api.Request
{
    public interface IReportQueryBase
    {
        string? DateMode { get; set; }
        string EndDateTime { get; set; }
        int Length { get; set; }
        string? Sort { get; set; }
        SortDir SortDir { get; set; }
        int Start { get; set; }
        string StartDateTime { get; set; }
    }
}