using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.Services.Report.Interface
{
    public interface IFilterService
    {
        DateTime GetStartDate(IReportFilter filter);

        DateTime GetEndTime(IReportFilter filter);

        Task<DateTime> GetEndTimeWithLimit(IReportFilter filter);
    }
}