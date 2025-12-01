using Poker.CMS.Report.Api.Models.Api.Request.TableProfitLog;
using Poker.CMS.Report.Api.Models.Api.Response.TableProfitLog;

namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    public interface ITableProfitLogAppService
    {
        Task<TableProfitLogResponse> GetList(QueryTableProfitLog condition);

        Task<long> Migrate(DateTime endTime);

        Task UpdateSummaryLastMonthAsync();

        Task UpdateSummaryLastWeekAsync();

        Task UpdateSummaryYesterdayAsync();
    }
}