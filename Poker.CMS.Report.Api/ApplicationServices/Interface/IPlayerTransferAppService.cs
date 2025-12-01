using Poker.CMS.Report.Api.Models.Api.Request.PlayerTransfer;
using Poker.CMS.Report.Api.Models.Api.Response.PlayerTransfer;

namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    public interface IPlayerTransferAppService
    {
        Task<MemoryStream> GetExcelFileAsync(QueryPlayerTransferExcel query);

        Task<PlayerTransferResponse> GetList(QueryPlayerTransfer query);

        Task<byte[]> GetPDF(string id);

        Task<long> Migrate(DateTime endTime);

        /// <summary>
        /// 更新上個月的彙總
        /// </summary>
        Task UpdateSummaryLastMonthAsync();

        /// <summary>
        /// 更新上週的彙總
        /// </summary>
        Task UpdateSummaryLastWeekAsync();

        /// <summary>
        /// 更新昨日彙總
        /// </summary>
        Task UpdateSummaryYesterdayAsync();
    }
}