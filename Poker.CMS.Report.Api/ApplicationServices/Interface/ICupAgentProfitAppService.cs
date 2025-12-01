using Poker.CMS.Report.Api.Models.Api.Request.CupAgentProfit;
using Poker.CMS.Report.Api.Models.Api.Response.CupAgentProfit;

namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    public interface ICupAgentProfitAppService
    {
        Task<CupAgentProfitResponse> GetListAsync(QueryCupAgentProfit query);
        Task<CupApiAgentProfitResponse> GetApiListAsync(QueryApiCupAgentProfit query);
    }
}


