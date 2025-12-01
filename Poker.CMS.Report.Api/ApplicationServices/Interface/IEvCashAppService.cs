using Poker.CMS.Report.Api.Models.Api.Request;
using Poker.CMS.Report.Api.Models.Api.Response;

namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    public interface IEvCashAppService
    {
        Task<TResponse> GetListAsync<TResponse, TModel>(IQueryEvCash query)
      where TResponse : BaseReportResponse<TModel>;
    }
}
