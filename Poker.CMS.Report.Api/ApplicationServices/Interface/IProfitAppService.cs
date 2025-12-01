using Poker.CMS.Report.Api.Models.Api.Request;
using Poker.CMS.Report.Api.Models.Api.Response;

namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    public interface IProfitAppService
    {
        Task<TResponse> GetListAsync<TResponse, TModel>(IQueryProfit query)
              where TResponse : BaseReportResponse<TModel>;
    }
}
