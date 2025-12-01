using Poker.CMS.Report.Api.Models.Api.Request;
using Poker.CMS.Report.Api.Models.Api.Request.ProfitLog;
using Poker.CMS.Report.Api.Models.Api.Response.ProfitLog;

namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    public interface IProfitLogAppService
    {
        Task<long> Migrate(DateTime endTime);

        Task UpdateSummaryLastMonthAsync();

        Task UpdateSummaryLastWeekAsync();

        Task UpdateSummaryYesterdayAsync();

        Task<ProfitLogResponse> GetList(QueryProfitLog query);

        Task<ProfitLogResponseForAgent> GetListForAgent(AgentQueryBase query);

        Task<MemoryStream> GetExcelFileAsync(QueryProfitLogExcel query);
    }
}