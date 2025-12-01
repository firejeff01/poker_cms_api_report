using Poker.CMS.Api.Models.Api.Request.EVCashoutLog;
using Poker.CMS.Report.Api.Models.Api.Request.EVCashoutLog;
using Poker.CMS.Report.Api.Models.Api.Response.EVCashoutLog;

namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    public interface IEVCashoutLogAppService
    {
        // Task<EVCashoutLogResponse> GetList(QueryEVCashoutLog condition);

        Task<EVCashoutLogResponse> GetList(QueryEVCashoutLog query);

        Task<EVCashoutLogResponseForAgent> GetListForAgent(QueryEVCashoutLogForAgent condition);

        // Task<byte[]> GetExcelFile(QueryEVCashoutLogExcel queryExcel);

        Task<MemoryStream> GetExcelFile(QueryEVCashoutLogExcel queryExcel);

        Task<long> Migrate(DateTime endTime);

        Task UpdateSummaryLastMonthAsync();

        Task UpdateSummaryLastWeekAsync();

        Task UpdateSummaryYesterdayAsync();
    }
}