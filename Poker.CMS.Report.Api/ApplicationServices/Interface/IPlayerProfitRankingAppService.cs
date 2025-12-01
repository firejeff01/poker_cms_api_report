using Poker.CMS.Report.Api.Models.Api.Request.PlayerProfitRanking;
using Poker.CMS.Report.Api.Models.Api.Response.PlayerProfitRanking;

namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    public interface IPlayerProfitRankingAppService
    {
        Task<MemoryStream> GetExcelFileAsync(QueryPlayerProfitRankingExcel queryExcel);

        Task<PlayerProfitRankingResponse> GetListAsync(QueryPlayerProfitRanking query);

    }
}