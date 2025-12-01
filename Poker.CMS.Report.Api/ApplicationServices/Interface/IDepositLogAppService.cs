using Poker.CMS.Report.Api.Models.Api.Request.DepositLog;
using Poker.CMS.Report.Api.Models.Api.Response.DepositLog;

namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    public interface IDepositLogAppService
    {
       // Task<byte[]> GetExcelFileAsync(QueryDepositLogExcel query);

        Task<MemoryStream> GetExcelFileAsync(QueryDepositLogExcel query);

       // Task<DepositLogResponse> GetList(QueryDepositLog query);

        Task<DepositLogResponse> GetList(QueryDepositLog query);

        Task<byte[]> GetPDF(string id);

        Task<long> Migrate(DateTime endTime);

        Task UpdateSummaryLastMonthAsync();

        Task UpdateSummaryLastWeekAsync();

        Task UpdateSummaryYesterdayAsync();
    }
}