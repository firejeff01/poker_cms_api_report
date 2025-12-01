using Poker.CMS.Report.Api.Models.Api.Request;
using Poker.CMS.Report.Api.Models.Api.Request.BetLog;
using Poker.CMS.Report.Api.Models.Api.Response.BetLog;

namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    public interface IBetLogAppService
    {
        Task<BetLogResponseForAgent> GetListForAgent(AgentQueryBase query);

        Task<BetLogResponse> GetListAsync(QueryBetLog query);

        Task<MemoryStream> GetExcelFileAsync(QueryBetLogExcel query);
    }
}