using MongoDB.Bson;
using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.Models;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Poker.CMS.Report.Domain.Services.ReportFactory.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Filter = Poker.CMS.Report.Domain.DTOs.ProfitLog.Filter;
using SummaryData = Poker.CMS.Report.Domain.DTOs.ProfitLog.SummaryData;

namespace Poker.CMS.Report.Domain.Services.ReportFactory
{
    public class ProfitLogService : IReportFactory<ProfitLog, Filter, SummaryData>
    {
        private readonly IMongoDbRepository _mongoRepo;
        private readonly User _user;

        public ProfitLogService(
            IMongoDbRepository mongoRepo,
            ICurrentUserService userService,
            IFilterService filterService)
        {
            _mongoRepo = mongoRepo;
            _user = userService.User;
        }

        /// <summary>
        /// 依據查詢條件取得 mongodb 的查詢條件
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public FilterDefinition<ProfitLog> GetFilterDefinition(Filter filter)
        {
            var filterBuilder = Builders<ProfitLog>.Filter;

            var filters = filterBuilder.Gte(x => x.DateTime, filter.StartDateTime) &
                          filterBuilder.Lte(x => x.DateTime, filter.EndDateTime);

            if (!string.IsNullOrEmpty(filter.Search))
            {
                var orderIdFilter = filterBuilder.Regex(x => x.OrderId, new BsonRegularExpression(filter.Search, "i"));
                var agentNameFilter = filterBuilder.Eq(x => x.AgentName, filter.Search);
                var accountFilter = filterBuilder.Eq(x => x.Account, filter.Search);

                var finalFilter = filterBuilder.Or(orderIdFilter, agentNameFilter, accountFilter);
                filters &= finalFilter;
            }

            if (filter.ExcelIdList != null && filter.ExcelIdList.Any())
            {
                filters &= filterBuilder.In(x => x.Id, filter.ExcelIdList);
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
        /// 根據查詢條件取得加總後的數據
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public async Task<SummaryData> GetAggregatedSummaryAsync(Filter filter)
        {
            var collection = _mongoRepo.GetCollection<ProfitLog>();
            var matchFilter = GetFilterDefinition(filter);

            var find = collection.Find(matchFilter);
            if (await find.AnyAsync())
            {
                var pipeline = new EmptyPipelineDefinition<ProfitLog>()
                  .Match(matchFilter)
                  .Group(r => 1,
                      g => new SummaryData
                      {
                          ShopRevenue = g.Sum(x => x.ShopRevenue > 0 ? x.ShopRevenue : 0),
                          HostWithdrawal = g.Sum(x => x.HostWithdrawal > 0 ? x.HostWithdrawal : 0),
                          Deposit = g.Sum(x => x.Deposit > 0 ? x.Deposit : 0),
                          Withdrawal = g.Sum(x => x.Withdrawal < 0 ? x.Withdrawal : 0)
                      }
                  );

                return await collection.Aggregate(pipeline).FirstOrDefaultAsync();
            }

            return new SummaryData();
        }

        /// <summary>
        /// 只有基本的查詢條件(時間區間, DateMode, GA ID or Agent ID)
        /// </summary>
        /// <returns></returns>
        public bool CanRetrieveSummaryFromMongoDB(Filter filter)
        {
            if (filter.DateMode == null || filter.DateMode.Value == QueryDateMode.NotIndicated)
            {
                return false;
            }

            if (!string.IsNullOrEmpty(filter.Search))
            {
                return false;
            }

            return true;
        }
    }
}