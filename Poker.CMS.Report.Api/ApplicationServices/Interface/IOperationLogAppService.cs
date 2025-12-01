using Poker.CMS.Report.Api.Models.Api.Request.OperationLog;
using Poker.CMS.Report.Api.Models.Api.Response;
using Poker.CMS.Report.Api.Models.Api.Response.OperationLog;

namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    public interface IOperationLogAppService
    {
        Task<BaseReportResponse<Record>> GetListAsync(Query query);
    }
}
