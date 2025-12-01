using MongoDB.Driver;
using Poker.CMS.Report.Domain.DTOs.Interface;
using Poker.CMS.Report.Domain.Helpers.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Domain.Services.ReportFilter.Interface;

namespace Poker.CMS.Report.Domain.Helpers
{
    public class MongoListHelper<TDbModel, TFilter> : IMongoListHelper<TDbModel, TFilter>
        where TFilter : class, IReportFilter, new()
    {
        private readonly IMongoDbRepository _mongoRepo;
        private readonly IMongoQueryHelper<TDbModel> _sortHelper;
        private readonly IReportFilterDefinition<TDbModel, TFilter> _filter;

        public MongoListHelper(IMongoDbRepository mongoDbRepository      
              ,IMongoQueryHelper<TDbModel> helper
              ,IReportFilterDefinition<TDbModel, TFilter> filter)
        {
            _mongoRepo = mongoDbRepository;
            _sortHelper = helper;
            _filter = filter;
        }

        /// <summary>
        /// 取得報表列表
        /// </summary>
        /// <param name="queryFilter"></param>
        /// <returns></returns>
        public async Task<(IEnumerable<TDbModel> list, long totalCount)> GetListAsync(TFilter queryFilter)
        {
            // 獲取 Mongo 集合
            var collection = _mongoRepo.GetCollection<TDbModel>();

            // 使用工廠獲取過濾條件
            var filterDefinition = _filter.GetFilterDefinition(queryFilter);

            // 查詢
            var find = collection.Find(filterDefinition);

            // 計算總筆數
            var totalCount = await find.CountDocumentsAsync();

            // 執行排序和分頁
            var sortedAndPagedQuery = _sortHelper.Page(_sortHelper.Sort(find, queryFilter.SortDTO), queryFilter.SortDTO);

            var projected = sortedAndPagedQuery.Project<TDbModel>(Builders<TDbModel>.Projection.Expression(x => x));

            // 取得結果列表
            var list = await projected.ToListAsync();

            return (list, totalCount);
        }
    }
}