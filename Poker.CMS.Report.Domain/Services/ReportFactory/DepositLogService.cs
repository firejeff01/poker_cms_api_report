using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Report.Domain.DTOs.DepositLog;
using Poker.CMS.Report.Domain.Models;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.ReportFactory.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Filter = Poker.CMS.Report.Domain.DTOs.DepositLog.Filter;

namespace Poker.CMS.Report.Domain.Services.ReportFactory
{
    public class DepositLogService : IReportFactory<DepositLog, Filter, SummaryData>
    {
        private readonly IMongoDbRepository _mongoDb;
        private readonly IAgentService _agentService;
        private readonly User _user;

        public DepositLogService(
            IMongoDbRepository mongoDb,
            IAgentService agentService,
            ICurrentUserService userService)
        {
            _mongoDb = mongoDb;
            _agentService = agentService;
            _user = userService.User;
        }

        public FilterDefinition<DepositLog> GetFilterDefinition(Filter filter)
        {
            var filterBuilder = Builders<DepositLog>.Filter;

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

            if (filter.ExcelIdList != null && filter.ExcelIdList.Any())
            {
                filters &= filterBuilder.In(x => x.Id, filter.ExcelIdList);
            }

            if (!string.IsNullOrEmpty(filter.Search))
            {
                var agents = _agentService.GetAgents();
                var agentId = agents.Where(x => x.AgentName.Contains(filter.Search) || x.CompanyName.Contains(filter.Search)).Select(x => x.Id).FirstOrDefault();

                if (agentId != 0)
                {
                    filters &= filterBuilder.Eq(x => x.AgentId, agentId);
                }
                else if (long.TryParse(filter.Search, out long client_uid))
                {
                    filters &= filterBuilder.Eq(x => x.ClientUid, client_uid);
                }
                else
                {
                    filters &= filterBuilder.Or(
                        filterBuilder.Eq(x => x.RoundId, filter.Search),
                        filterBuilder.Eq(x => x.Account, filter.Search)
                    );
                }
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
        /// 根據查詢條件取得加總後的數據
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public async Task<SummaryData> GetAggregatedSummaryAsync(Filter filter)
        {
            var collection = _mongoDb.GetCollection<DepositLog>();
            var matchFilter = GetFilterDefinition(filter);

            var find = collection.Find(matchFilter);
            var any = await find.AnyAsync();
            if (!any)
            {
                return new SummaryData();
            }

            var pipeline = new EmptyPipelineDefinition<DepositLog>()
              .Match(matchFilter)
              .Group(r => 1,
                  g => new SummaryData
                  {
                      Count = g.Count(),
                      AddDeposit = g.Sum(x => x.AddDeposit),
                      LastPk = g.Max(x => x.Pk)
                  });
            var result = await collection.Aggregate(pipeline).FirstOrDefaultAsync();
            return result ?? new SummaryData();
        }

        /// <summary>
        /// 是否可以從MongoDB彙總取得Summary
        /// </summary>
        /// <returns></returns>
        public bool CanRetrieveSummaryFromMongoDB(Filter filter)
        {
            if (!string.IsNullOrEmpty(filter.Search))
                return false;

            if (DateTimeHelper.IsFullDayInSameDay(filter.StartDateTime, filter.EndDateTime) ||
                DateTimeHelper.IsFullWeek(filter.StartDateTime, filter.EndDateTime) ||
                DateTimeHelper.IsFullMonth(filter.StartDateTime, filter.EndDateTime))
                return true;

            return false;
        }
    }
}