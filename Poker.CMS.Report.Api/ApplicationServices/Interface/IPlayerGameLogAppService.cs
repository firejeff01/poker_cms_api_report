using Poker.CMS.Report.Api.Models.Api.Request.PlayerGameLog;
using Poker.CMS.Report.Api.Models.Api.Response.PlayerGameLog;

namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    public interface IPlayerGameLogAppService
    {
       // Task<byte[]> GetExcelFileAsync(QueryPlayerGameLogExcel queryExcel);

        Task<MemoryStream> GetExcelFileAsync(QueryPlayerGameLogExcel queryExcel);

        //Task<PlayerGameLogResponse> GetListAsync(QueryPlayerGameLog query);

        Task<PlayerGameLogResponse> GetListAsync(QueryPlayerGameLog query);

        Task<byte[]> GetPDFAsync(QueryPlayerGameLogPDF query);

        bool ResetRoundCount(Poker.CMS.Report.Domain.DTOs.PlayerGameLog.Filter filter);

        Task UpdateFrom(DateTime startDateTime);

        Task UpdateRoundCountFrom(DateTime startDateTime);
    }
}