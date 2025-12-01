using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.AgentProfit;
using Poker.CMS.Report.Domain.Models;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.ReportFactory.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using AgentProfitOld = Poker.CMS.Report.Infrastructure.Entities.MongoDB.AgentProfitOld;

namespace Poker.CMS.Report.Domain.Services.ReportFactory
{
    /// <summary>
    /// 代理盈虧 Service
    /// </summary>
    public class AgentProfitService :
        IReportFactory<AgentProfitOld, Filter, SummaryData>
    {
        private readonly IMongoDbRepository _mongoRepo;
        private readonly User _user;

        /// <summary>
        /// constructor
        /// </summary>
        /// <param name="mongoRepo"></param>
        /// <param name="listService"></param>
        /// <param name="user"></param>
        public AgentProfitService(
            IMongoDbRepository mongoRepo,
            ICurrentUserService userService)
        {
            _mongoRepo = mongoRepo;
            _user = userService.User;
        }

        /// <summary>
        /// 根據查詢條件取得加總後的數據
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public async Task<SummaryData> GetAggregatedSummaryAsync(Filter filter)
        {
            var collection = _mongoRepo.GetCollection<AgentProfitOld>();

            var matchFilter = GetFilterDefinition(filter);

            var find = await collection.FindAsync(matchFilter);
            if (!await find.AnyAsync())
            {
                return new SummaryData();
            }

            var pipeline = new EmptyPipelineDefinition<AgentProfitOld>()
              .Match(matchFilter)
              .Group(r => 1,
                  g => new SummaryData
                  {
                      IncomeGold = g.Sum(x => x.IncomeGold),
                      AgentSplitGold = g.Sum(x => x.AgentSplitGold),
                      GASplitGold = g.Sum(x => x.GASplitGold),
                      SplitGold = g.Sum(x => x.SplitGold)
                  }
              );

            return await collection.Aggregate(pipeline).FirstOrDefaultAsync();
        }

        /// <summary>
        /// 依據查詢條件取得 MongoDB 過濾條件
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public FilterDefinition<AgentProfitOld> GetFilterDefinition(Filter filter)
        {
            var filterBuilder = Builders<AgentProfitOld>.Filter;

            var filters = filterBuilder.Gte(x => x.CreateTime, filter.StartDateTime) &
              filterBuilder.Lte(x => x.CreateTime, filter.EndDateTime);

            if (filter.Id != null)
            {
                filters &= filterBuilder.Eq(x => x.Id, filter.Id);
            }

            if (filter.GaId != null)
            {
                filters &= filterBuilder.Eq(x => x.GaId, filter.GaId);
            }

            if (filter.AgentId != null)
            {
                filters &= filterBuilder.Eq(x => x.AgentId, filter.AgentId);
            }

            if (!string.IsNullOrEmpty(filter.Search))
            {
                var roundIdFilter = filterBuilder.Eq(x => x.RoundId, filter.Search);
                var agentNameFilter = filterBuilder.Eq(x => x.AgentName, filter.Search);
                var companyNameFilter = filterBuilder.Eq(x => x.CompanyName, filter.Search);
                var gaNameFilter = filterBuilder.Eq(x => x.GaName, filter.Search);
                var gaCompanyNameFilter = filterBuilder.Eq(x => x.GaCompanyName, filter.Search);

                var finalFilter = filterBuilder.Or(roundIdFilter, agentNameFilter, companyNameFilter, gaNameFilter, gaCompanyNameFilter);
                filters &= finalFilter;
            }

            if (!string.IsNullOrEmpty(filter.IncomeType))
            {
                filters &= filterBuilder.Eq(x => x.IncomeType, filter.IncomeType);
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

            return filters;
        }

        /// <summary>
        /// 是否可以從 MongoDB agent_profit_summar 彙總取得Summary
        /// </summary>
        /// <returns></returns>
        public bool CanRetrieveSummaryFromMongoDB(Filter filter)
        {
            if (!string.IsNullOrEmpty(filter.Search))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(filter.IncomeType))
            {
                return false;
            }

            if (filter.DateMode != null)
                return true;

            return false;
        }
    }
}