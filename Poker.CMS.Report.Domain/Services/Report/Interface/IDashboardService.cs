using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Filter = Poker.CMS.Report.Domain.DTOs.DashboardLog.Filter;

namespace Poker.CMS.Report.Domain.Services.Report.Interface
{
    public interface IDashboardService
    {
        Task<DashboardLog> GetListAsync(Filter filter);
        Task<GamesProportion> GetGamesProportion(Filter filter);
        Filter GetPreviousFilter(Filter filter);
        Task<string> GetMaximum(Filter filter, string item);
    }
}
