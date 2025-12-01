using Poker.CMS.Report.Domain.DTOs.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Domain.Services.Report.Interface
{
    /// <summary>
    /// 產生列表(清單)的服務介面
    /// </summary>
    /// <typeparam name="TDbModel"></typeparam>
    /// <typeparam name="TFilter"></typeparam>
    public interface IReportListService<TDbModel, TFilter>
        where TDbModel : class, IReportId
        where TFilter : class, IReportFilter
    {

        Task<(IEnumerable<TDbModel> list, long totalCount)> GetListAsync(TFilter queryFilter);
    }
}
