using Poker.CMS.Report.Api.Models.Api.Request.Dashboard;
using Poker.CMS.Report.Api.Models.Api.Response.Dashboard;

namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    public interface IDashboardAppService
    {
        //Task<DashboardResponse> GetList(QueryDashboard condition);

        Task<DashboardResponse> GetList(QueryDashboard query);

        Task Migrate();

        Task UpdateSummaryYesterdayAsync();
    }
}