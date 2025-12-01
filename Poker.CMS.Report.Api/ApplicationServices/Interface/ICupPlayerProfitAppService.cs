using Poker.CMS.Report.Api.Models.Api.Request.CupPlayerProfit;
using Poker.CMS.Report.Api.Models.Api.Response.CupPlayerProfit;

namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    public interface ICupPlayerProfitAppService
    {
        Task<CupPlayerProfitResponse> GetListAsync(QueryCupPlayerProfit query);
        Task<CupApiPlayerProfitResponse> GetApiListAsync(QueryApiCupPlayerProfit query);
    }
}


