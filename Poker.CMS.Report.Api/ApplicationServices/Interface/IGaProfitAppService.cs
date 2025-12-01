using Poker.CMS.Report.Api.Models.Api.Request.AgentProfit;
using Poker.CMS.Report.Api.Models.Api.Response.GAProfit;

namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    public interface IGAProfitAppService
    {
        Task<MemoryStream> GetExcelFileAsync(QueryAgentProfitExcel queryExcel);

        Task<GAProfitResponse> GetListAsync(QueryAgentProfit query);

        Task<byte[]> GetPDFAsync(string id);
    }
}