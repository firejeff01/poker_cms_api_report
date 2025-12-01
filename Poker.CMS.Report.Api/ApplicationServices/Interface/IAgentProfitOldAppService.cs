using Poker.CMS.Report.Api.Models.Api.Request.AgentProfit;
using Poker.CMS.Report.Api.Models.Api.Response.AgentProfit;


namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    public interface IAgentProfitOldAppService
    {
        Task<MemoryStream> GetExcelFileAsync(QueryAgentProfitExcel queryExcel);
        Task<AgentProfitResponse> GetListAsync(QueryAgentProfit query);
        Task<AgentProfitResponseForAgent> GetListForAgentAsync(QueryAgentProfitForAgent query);
        Task<byte[]> GetPDFAsync(string id);
        Task Migrate(DateTime endTime);
        Task UpdateSummaryLastMonthAsync();
        Task UpdateSummaryLastWeekAsync();
        Task UpdateSummaryYesterdayAsync();
    }
}