using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.Interface;
using Poker.CMS.Report.Domain.Models;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Domain.Services.Report.Interface
{
    public interface IReportService<TDbModel, TSummaryDbModel, TFilter, TSummaryData> : IReportListService<TDbModel, TFilter>
        where TDbModel : class, IReportId
        where TSummaryDbModel : class, ISummaryDbModel
        where TFilter : class, IReportFilter, ISummaryFilter
        where TSummaryData : class
    {
        Task<TSummaryData> GetAggregatedSummaryByQueryAsync(QueryDateMode mode, Agent? agent = null, int? gaId = null);

        Task<long> GetCountAsync(TFilter queryFilter);

        Task<IEnumerable<TDbModel>> GetListNoPageAsync(TFilter queryFilter);

        TFilter GetPreviousFilter(TFilter filter);

        Task<TDbModel> GetRecordAsync(string id);

        Task<TSummaryDbModel> GetSummaryAsync(TFilter filter);

        Task<TSummaryDbModel?> GetSummaryFromCacheAsync(ISummaryFilter filter);

        Task MigrateRealtimeSummaryAsync();

        Task UpsertAsync(QueryDateMode mode);

        Task<TSummaryDbModel> GetPreviousSummaryAsync(TFilter filter);
    }
}