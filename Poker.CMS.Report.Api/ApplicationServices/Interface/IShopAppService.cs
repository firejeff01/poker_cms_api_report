using Poker.CMS.Report.Api.Models.Api.Request;
using Poker.CMS.Report.Api.Models.Api.Response;

namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    public interface IShopAppService
    {
        Task<TResponse> GetListAsync<TResponse, TModel>(IQueryShop query)
      where TResponse : BaseReportResponse<TModel>;
    }
}
