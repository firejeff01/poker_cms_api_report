using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.Models;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.ReportFactory.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Filter = Poker.CMS.Report.Domain.DTOs.StoreTradeLog.Filter;
using SummaryData = Poker.CMS.Report.Domain.DTOs.StoreTradeLog.SummaryData;

namespace Poker.CMS.Report.Domain.Services.ReportFactory
{
    public class StoreTradeLogService : IReportFactory<StoreTradeLog, Filter, SummaryData>
    {
        private readonly IMongoDbRepository _mongoDb;
        private readonly User _user;

        public StoreTradeLogService(
            IMongoDbRepository mongoDb,
            ICurrentUserService userService
            )
        {
            _mongoDb = mongoDb;
            _user = userService.User;
        }

        /// <summary>
        /// 依據查詢條件取得 mongodb 的查詢條件
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public FilterDefinition<StoreTradeLog> GetFilterDefinition(Filter filter)
        {
            var filterBuilder = Builders<StoreTradeLog>.Filter;

            var filters = filterBuilder.Gte(x => x.CreateTime, filter.StartDateTime) &
                          filterBuilder.Lte(x => x.CreateTime, filter.EndDateTime);

            if (!string.IsNullOrEmpty(filter.Search))
            {
                var agentNameFilter = filterBuilder.Eq(x => x.AgentName, filter.Search);
                var accountFilter = filterBuilder.Eq(x => x.Account, filter.Search);
                var nicknameFilter = filterBuilder.Eq(x => x.Nickname, filter.Search);
                var productIdFilter = filterBuilder.Eq(x => x.ProductId, filter.Search);
                var productNameFilter = filterBuilder.Eq(x => x.ProductName, filter.Search);

                var finalFilter = filterBuilder.Or(agentNameFilter, accountFilter, nicknameFilter, productIdFilter, productNameFilter);
                filters &= finalFilter;
            }

            if (_user.IsAuthenticated)
            {
                if (_user.Role == Role.Agent)
                    filters &= filterBuilder.Eq(x => x.AgentId, _user.AgentId);
                else if (_user.Role == Role.GA)
                    filters &= filterBuilder.Eq(x => x.GaId, _user.GaId);
            }
            else
            {
                if (filter.GaId != null)
                    filters &= filterBuilder.Eq(x => x.GaId, filter.GaId);

                if (filter.AgentId != null)
                    filters &= filterBuilder.Eq(x => x.AgentId, filter.AgentId);
            }

            return filters;
        }

        /// <summary>
        /// 是否可以從MongoDB彙總取得Summary
        /// </summary>
        /// <returns></returns>
        public bool CanRetrieveSummaryFromMongoDB(Filter filter)
        {
            if (filter.DateMode == null || filter.DateMode.Value == QueryDateMode.NotIndicated)
                return false;

            if (!string.IsNullOrEmpty(filter.Search))
                return false;

            return true;
        }

        /// <summary>
        /// 根據查詢條件取得加總後的數據
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public async Task<SummaryData> GetAggregatedSummaryAsync(Filter filter)
        {
            var collection = _mongoDb.GetCollection<StoreTradeLog>();
            var matchFilter = GetFilterDefinition(filter);

            var find = collection.Find(matchFilter);
            if (await find.AnyAsync())
            {
                var pipeline = new EmptyPipelineDefinition<StoreTradeLog>()
                  .Match(matchFilter)
                  .Group(r => 1,
                      g => new SummaryData
                      {
                          GoldAmount = g.Sum(x => x.Gold),
                          GaSplitGoldAmount = g.Sum(x => x.GaSplitGold),
                          AgentSplitGoldAmount = g.Sum(x => x.AgentSplitGold),
                      }
                  );

                return await collection.Aggregate(pipeline).FirstOrDefaultAsync();
            }

            return new SummaryData();
        }
    }
}
