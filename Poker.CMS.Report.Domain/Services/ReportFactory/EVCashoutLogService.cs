using AutoMapper;
using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.EVCashoutLog;
using Poker.CMS.Report.Domain.Models;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.ReportFactory.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Filter = Poker.CMS.Report.Domain.DTOs.EVCashoutLog.Filter;

namespace Poker.CMS.Report.Domain.Services.ReportFactory
{
    public class EVCashoutLogService
        : IReportFactory<EVCashoutLog, Filter, SummaryData>
    {
        private readonly IMongoDbRepository _mongoDb;
        private readonly User _user;

        public EVCashoutLogService(
            IMongoDbRepository mongoDb,
            ICurrentUserService userService)
        {
            _mongoDb = mongoDb;
            _user = userService.User;
        }

        /// <summary>
        /// 依據查詢條件取得 mongodb 的查詢條件
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public FilterDefinition<EVCashoutLog> GetFilterDefinition(Filter filter)
        {
            var filterBuilder = Builders<EVCashoutLog>.Filter;

            var filters = filterBuilder.Gte(x => x.RoundEndTime, filter.StartDateTime) &
                          filterBuilder.Lte(x => x.RoundEndTime, filter.EndDateTime);

            if (!string.IsNullOrEmpty(filter.Search))
            {
                var isClientUid = long.TryParse(filter.Search, out long clientUid);

                var filtersList = new List<FilterDefinition<EVCashoutLog>>();

                if (isClientUid)
                    filtersList.Add(filterBuilder.Eq(x => x.ClientUid, clientUid));
                filtersList.Add(filterBuilder.Eq(x => x.AgentName, filter.Search));
                filtersList.Add(filterBuilder.Eq(x => x.Account, filter.Search));
                filtersList.Add(filterBuilder.Eq(x => x.Nickname, filter.Search));
                filtersList.Add(filterBuilder.Eq(x => x.RoundId, filter.Search));

                var finalFilter = filterBuilder.Or(filtersList);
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
            var collection = _mongoDb.GetCollection<EVCashoutLog>();
            var matchFilter = GetFilterDefinition(filter);

            var find = collection.Find(matchFilter);
            if (await find.AnyAsync())
            {
                var pipeline = new EmptyPipelineDefinition<EVCashoutLog>()
                  .Match(matchFilter)
                  .Group(r => 1,
                      g => new SummaryData
                      {
                          EvTotalAmount = g.Where(x => x.IsBuy == 1).Sum(x => x.EvGold),
                          EvTotalBonus = g.Where(x => x.IsBuy == 1).Sum(x => x.EvEarnings),
                          EvTotalCount = g.Count(),
                          EvAcceptCount = g.Count(x => x.IsBuy == 1),
                          EvRejectCount = g.Count(x => x.IsBuy == 0)
                      }
                  );

                return await collection.Aggregate(pipeline).FirstOrDefaultAsync();
            }

            return new SummaryData();
        }
    }
}
