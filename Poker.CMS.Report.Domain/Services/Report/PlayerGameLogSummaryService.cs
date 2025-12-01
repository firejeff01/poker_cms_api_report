// 玩家牌局跟牌局座位的彙總資料是一樣的

using AutoMapper;
using MongoDB.Driver;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Filter = Poker.CMS.Report.Domain.DTOs.PlayerGameLog.Filter;
using PlayerGameLog = Poker.CMS.Report.Infrastructure.Entities.MongoDB.PlayerGameLog;
using SummaryData = Poker.CMS.Report.Domain.DTOs.RoundSeatLog.SummaryData;

namespace Poker.CMS.Report.Domain.Services.Report
{
    public class PlayerGameLogSummaryService : IPlayerGameLogSummaryService
    {
        private readonly IMongoDbRepository _mongoDb;
        private readonly IAgentService _agentService;
        private readonly IMapper _mapper;
        private readonly IRoundCountService _roundCountService;

        public PlayerGameLogSummaryService(
             IMongoDbRepository mongoDb,
             IAgentService agentService,
             IMapper mapper,
             IRoundCountService roundCountService)
        {
            _mongoDb = mongoDb;
            _agentService = agentService;
            _mapper = mapper;
            _roundCountService = roundCountService;
        }

        public async Task<SummaryData> GetAggregatedSummaryAsync(Filter filter)
        {
            if (filter.DateMode != null)
            {
                var mode = filter.DateMode.Value;
                var (start, end) = mode.GetTimeDuration();
                filter.StartDateTime = start;
                filter.EndDateTime = end;
            }

            var collection = _mongoDb.GetCollection<PlayerGameLog>();
            var matchFilter = GetFilterDefinition(filter);

            var find = await collection.FindAsync(matchFilter);

            if (!await find.AnyAsync())
            {
                return new SummaryData();
            }

            var pipeline = new EmptyPipelineDefinition<PlayerGameLog>()
                .Match(matchFilter)
                .Group(
                    r => 1,
                    g => new SummaryData
                    {
                        PlayerCount = g.Select(x => x.ClientUid).Distinct().Count(),
                        Contribution = g.Sum(x => x.Contribution),
                        RakeGold = g.Sum(x => x.RakeGold),
                        GoldAdd = g.Sum(x => x.GoldAdd),
                        RoundCount = g.Sum(x => x.RoundIdCount),
                    });

            var options = new AggregateOptions { AllowDiskUse = true };
            var summary = await collection.Aggregate(pipeline, options).FirstOrDefaultAsync();

            if (NeedToResetRoundCount(filter))
                summary.RoundCount = await GetRoundCount(filter, summary.RoundCount);

            return summary;
        }

        public FilterDefinition<PlayerGameLog> GetFilterDefinition(Filter filter)
        {
            var filterBuilder = Builders<PlayerGameLog>.Filter;

            var filters = filterBuilder.Gte(x => x.StartDateTime, filter.StartDateTime) &
                          filterBuilder.Lte(x => x.EndDateTime, filter.EndDateTime);

            if (filter.ClientUid != null)
            {
                filters &= filterBuilder.Eq(x => x.ClientUid, filter.ClientUid);
            }

            if (filter.ClientUidList != null && filter.ClientUidList.Any())
            {
                filters &= filterBuilder.In(x => x.ClientUid, filter.ClientUidList);
            }

            if (filter.GaId != null)
            {
                filters &= filterBuilder.Eq(x => x.GaId, filter.GaId);
            }

            if (filter.AgentId != null)
            {
                filters &= filterBuilder.Eq(x => x.AgentId, filter.AgentId);
            }

            if (!string.IsNullOrEmpty(filter.AgentName))
            {
                var agents = _agentService.GetAgents();
                var agent = agents.FirstOrDefault(x => x.AgentName == filter.AgentName);

                if (agent == null)
                {
                    filters &= filterBuilder.Eq(x => x.AgentId, -1);
                }
                else
                {
                    filters &= filterBuilder.Eq(x => x.AgentId, agent.Id);
                }
            }

            if (!string.IsNullOrEmpty(filter.Account))
            {
                filters &= filterBuilder.Eq(x => x.Account, filter.Account);
            }

            return filters;
        }

        /// <summary>
        /// 是否需要重新從 round_count 取得資料 (因為不同 ClientUid 可能參與到同一牌局, 因此把多人的 round count 加在一起是不合理的)
        /// 只要是查到個人玩家的資料都回傳 false
        /// </summary>
        /// <returns></returns>
        public bool NeedToResetRoundCount(Filter filter)
        {
            if (filter.ClientUid != null)
                return false;

            if (!string.IsNullOrEmpty(filter.Account))
                return false;

            return true;
        }

        /// <summary>
        /// 取得牌局數
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="originRoundCount"></param>
        /// <returns></returns>
        protected async Task<int> GetRoundCount(Filter filter, int originRoundCount)
        {
            if (NeedToResetRoundCount(filter))
            {
                var roundCountFilter = _mapper.Map<DTOs.RoundCount.Filter>(filter);

                if (!string.IsNullOrEmpty(filter.AgentName))
                {
                    var agents = _agentService.GetAgents();
                    var agent = agents.FirstOrDefault(x => x.AgentName == filter.AgentName);

                    if (agent == null)
                    {
                        roundCountFilter.AgentId = -1;
                    }
                    else
                    {
                        roundCountFilter.AgentId = agent.Id;
                    }
                }

                var count = await _roundCountService.GetAsync(roundCountFilter);
                return count;
            }

            return originRoundCount;
        }
    }
}