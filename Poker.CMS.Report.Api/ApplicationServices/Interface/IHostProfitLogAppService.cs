using Poker.CMS.Report.Api.Models.Api.Request.HostProfitLog;
using Poker.CMS.Report.Api.Models.Api.Response.HostProfitLog;

namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    public interface IHostProfitLogAppService
    {
        //Task<HostProfitLogResponse> GetList(QueryHostProfitLog condition);
        Task<HostProfitLogResponse> GetList(QueryHostProfitLog condition);
        Task<HostProfitLogResponseForAgent> GetListForAgent(QueryHostProfitLogForAgent condition);
        Task<HostProfitLogSummaryForAgent> GetSummaryListForAgent(QueryHostProfitLogForAgent condition);
        Task<long> Migrate(DateTime endTime);
        Task UpdateSummaryLastMonthAsync();
        Task UpdateSummaryLastWeekAsync();
        Task UpdateSummaryYesterdayAsync();
    }
}
