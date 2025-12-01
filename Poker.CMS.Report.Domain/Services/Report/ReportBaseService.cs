using MongoDB.Driver;
using Poker.CMS.Report.Domain.DTOs.Interface;
using Poker.CMS.Report.Domain.Helpers.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;

namespace Poker.CMS.Report.Domain.Services.Report
{
    public abstract class BaseReportListService<TDbModel, TFilter>
        where TDbModel : class, IReportId
        where TFilter : class, IReportFilter, new()
    {
        protected readonly IMongoDbRepository _mongoRepo;
        protected readonly IMongoQueryHelper<TDbModel> _sortService;

        public BaseReportListService(
            IMongoDbRepository mongoRepo,
            IMongoQueryHelper<TDbModel> sortService)
        {
            _mongoRepo = mongoRepo;
            _sortService = sortService;
        }

        protected async Task<(IEnumerable<TDbModel> list, long totalCount)> GetListInternalAsync(
            TFilter queryFilter,
            FilterDefinition<TDbModel> filterDefinition)
        {
            var collection = _mongoRepo.GetCollection<TDbModel>();
            var find = collection.Find(filterDefinition);

            var totalCount = await find.CountDocumentsAsync();

            // 排序 + 分頁
            var sortedAndPaged = _sortService.Page(
                _sortService.Sort(find, queryFilter.SortDTO),
                queryFilter.SortDTO);

            var projected = sortedAndPaged.Project<TDbModel>(
                Builders<TDbModel>.Projection.Expression(x => x));

            var list = await projected.ToListAsync();
            return (list, totalCount);
        }
    }

}
