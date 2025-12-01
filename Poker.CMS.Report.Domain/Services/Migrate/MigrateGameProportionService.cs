using AutoMapper;
using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Filter = Poker.CMS.Report.Domain.DTOs.DashboardLog.Filter;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    public class MigrateGameProportionService : MigrateDashboardBaseService<GamesProportion>, IMigrateGameProportionService
    {
        private readonly IMongoDbRepository _mongoDb;
        private readonly IMapper _mapper;
        private readonly IAgentService _agentService;
        private readonly IDashboardService _dashboardService;

        public MigrateGameProportionService(
            IMongoDbRepository mongoDb,
            IMapper mapper,
            IAgentService agentService,
            IAccountService accountService,
            IDashboardService dashboardService)
            : base(mongoDb, mapper, agentService)
        {
            _mongoDb = mongoDb;
            _mapper = mapper;
            _agentService = agentService;
            _dashboardService = dashboardService;
        }

        #region UpdateSummary

        /// <summary>
        /// 更新即時彙總寫入DB
        /// </summary>
        /// <returns></returns>
        public async Task MigrateRealtimeSummaryAsync()
        {
            await base.MigrateRealtimeSummaryAsync();
        }

        /// <summary>
        /// 更新彙總寫入DB
        /// </summary>
        /// <param name="mode"></param>
        /// <returns></returns>
        public async Task UpsertAsync()
        {
            await base.UpsertAsync();
        }
        /// <summary>
        /// (只有更新 mongoDB 才有用到)根據查詢條件取得加總後的數據
        /// </summary>
        /// <param name="mode"></param>
        /// <param name="agent"></param>
        /// <param name="gaId"></param>
        /// <returns></returns>
        protected override async Task<object> GetAggregatedSummaryByQueryAsync(
            QueryDateMode mode,
            Models.Agent? agent = null,
            int? gaId = null)
        {
            var filter = new Filter();

            var (start, end) = mode.GetTimeDuration();
            filter.DateMode = mode;
            filter.StartDateTime = start;
            filter.EndDateTime = end;
            filter.AgentId = agent?.Id;
            filter.GaId = gaId;

            var data = await CalculateRoundCountByGameType(filter);

            if (!data.Any())
                return new GamesProportion();

            await CalculateGameTypeProportion(data);
            return await ConvertToGamesProportion(data);
        }

        private async Task<List<GameTypeData>> CalculateRoundCountByGameType(Filter filter)
        {
            var previousLog = await GetPreviousSummaryAsync(filter);
            var roundProfitLog = GetRoundProfitLog(filter);

            return roundProfitLog
                .GroupBy(r => new { r.ServerId, r.RoundId })
                .GroupBy(gr => gr.Key.ServerId)
                .Select(g => new GameTypeData
                {
                    GameType = g.Key,
                    GameCount = g.Count() + GetGameCount(g.Key, previousLog)
                })
                .ToList();
        }

        private async Task CalculateGameTypeProportion(List<GameTypeData> data)
        {
            var totalCount = data.Sum(gc => gc.GameCount);

            if (totalCount > 0)
            {
                foreach (var game in data)
                {
                    game.GamePercent = Math.Round((double)game.GameCount / totalCount * 100, 2);
                }
            }

            var totalPercentage = Math.Round(data.Sum(g => g.GamePercent));
            var difference = 100 - totalPercentage;

            if (difference != 0)
            {
                var maxGame = data.OrderByDescending(g => g.GamePercent).First();
                maxGame.GamePercent += difference;
            }
        }

        private async Task<GamesProportion> ConvertToGamesProportion(List<GameTypeData> data)
        {
            var result = new GamesProportion
            {
                NLHCount = GetGameAmount(data, ServerId.NLH),
                SixPlusCount = GetGameAmount(data, ServerId.SixPlus),
                PLOCount = GetGameAmount(data, ServerId.PLO),
                AoFNLHCount = GetGameAmount(data, ServerId.AoFNLH),
                AoFPLOCount = GetGameAmount(data, ServerId.AoFPLO),
                TestNLHCount = GetGameAmount(data, ServerId.TestNLH),
                TestSixPlusCount = GetGameAmount(data, ServerId.TestSixPlus),
                TestPLOCount = GetGameAmount(data, ServerId.TestPLO),

                NLHPercent = GetGamePercent(data, ServerId.NLH),
                SixPlusPercent = GetGamePercent(data, ServerId.SixPlus),
                PLOPercent = GetGamePercent(data, ServerId.PLO),
                AoFNLHPercent = GetGamePercent(data, ServerId.AoFNLH),
                AoFPLOPercent = GetGamePercent(data, ServerId.AoFPLO),
                TestNLHPercent = GetGamePercent(data, ServerId.TestNLH),
                TestSixPlusPercent = GetGamePercent(data, ServerId.TestSixPlus),
                TestPLOPercent = GetGamePercent(data, ServerId.TestPLO),
            };
            return result;
        }

        /// <summary>
        /// 取得前一個區間的彙總資料
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        private async Task<GamesProportion> GetPreviousSummaryAsync(Filter filter)
        {
            var previousFilter = _mapper.Map<Filter>(filter);

            (DateTime start, DateTime end) = filter.DateMode == QueryDateMode.Yesterday
                ? (filter.StartDateTime.AddDays(-1), filter.EndDateTime.AddDays(-1))
                : filter.DateMode.Value.GetPrevious().GetTimeDuration();

            previousFilter.StartDateTime = start;
            previousFilter.EndDateTime = end;

            var previousData = await _dashboardService.GetGamesProportion(previousFilter);

            return previousData ?? new GamesProportion();
        }

        private IEnumerable<RoundProfitLog> GetRoundProfitLog(Filter filter)
        {
            var collection = _mongoDb.GetCollection<RoundProfitLog>();
            var filterBuilder = Builders<RoundProfitLog>.Filter;

            var filters = new List<FilterDefinition<RoundProfitLog>>
            {
                filterBuilder.Gte(x => x.RoundEndTime, filter.StartDateTime),
                filterBuilder.Lte(x => x.RoundEndTime, filter.EndDateTime)
            };

            if (filter.GaId != null)
                filters.Add(filterBuilder.Eq(x => x.GaId, filter.GaId));

            if (filter.AgentId != null)
                filters.Add(filterBuilder.Eq(x => x.AgentId, filter.AgentId));

            var filterDefinition = filterBuilder.And(filters);

            return collection.Find(filterDefinition)
                             .Project(s => new RoundProfitLog
                             {
                                 ServerId = s.ServerId,
                                 RoundId = s.RoundId
                             })
                             .ToList();
        }        

        private int GetGameCount(int gameType, GamesProportion data)
        {
            if (data == null)
                return 0;

            return gameType switch
            {
                (int)ServerId.NLH => data.NLHCount,
                (int)ServerId.SixPlus => data.SixPlusCount,
                (int)ServerId.PLO => data.PLOCount,
                (int)ServerId.AoFNLH => data.AoFNLHCount,
                (int)ServerId.AoFPLO => data.AoFPLOCount,
                (int)ServerId.TestNLH => data.TestNLHCount,
                (int)ServerId.TestSixPlus => data.TestSixPlusCount,
                (int)ServerId.TestPLO => data.TestPLOCount,
                _ => 0 // 預設值
            };
        }

        private int GetGameAmount(List<GameTypeData> gameCounts, ServerId gameType)
        {
            return gameCounts.FirstOrDefault(gt => gt.GameType == (int)gameType)?.GameCount ?? 0;
        }

        private string GetGamePercent(List<GameTypeData> gameCounts, ServerId gameType)
        {
            var gameData = gameCounts.FirstOrDefault(gt => gt.GameType == (int)gameType);

            return gameData != null ? $"{gameData.GamePercent}%" : "0%";
        }
        #endregion

        private class GameTypeData
        {
            public int GameType { get; set; }
            public int GameCount { get; set; }
            public double GamePercent { get; set; }
        }
    }
}
