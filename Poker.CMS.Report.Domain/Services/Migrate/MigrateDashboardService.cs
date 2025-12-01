using AutoMapper;
using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Filter = Poker.CMS.Report.Domain.DTOs.DashboardLog.Filter;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    public class MigrateDashboardService : MigrateDashboardBaseService<DashboardLog>, IMigrateDashboardService
    {
        private readonly IMongoDbRepository _mongoDb;
        private readonly IMapper _mapper;
        private readonly IAccountService _accountService;
        private readonly IDashboardService _dashboardService;

        public MigrateDashboardService(
            IMongoDbRepository mongoDb,
            IMapper mapper,
            IAgentService agentService,
            IAccountService accountService,
            IDashboardService dashboardService)
            : base(mongoDb, mapper, agentService)
        {
            _mongoDb = mongoDb;
            _mapper = mapper;
            _accountService = accountService;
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

            var result = await GetCurrentSummaryAsync(filter);
            await GetDataTrendAsync(result, filter);

            return result;
        }

        private async Task<DashboardLog> GetCurrentSummaryAsync(Filter filter)
        {           
            var agentProfits = GetAgentProfit(filter);　// 拆帳後收益: AgentSplitGold
            var trnsferData = GetAgentTransfer(filter);
            var roundCount = GetRoundCount(filter);
            var publicSeaTablesCount = GetPublicSeaTablesCount(filter);
            var agentData = GetAgentData(filter);
            var gamePlayerData = GetAgentOnlineLog(filter);
            var onlineData = GetOnlineLog(filter);
            var numberOfAccounts = GetAccountAmount(filter);
            var previousLog = await GetPreviousSummaryAsync(filter);
            
            var result = new DashboardLog
            {
                TotalProfit = previousLog.TotalProfit + agentProfits.DailyProfits,
                MonthProfit = agentProfits.MonthlyProfits,
                Rounds = previousLog.Rounds + roundCount,
                Agents = agentData.Count(),
                Players = gamePlayerData?.PplNum ?? 0,
                Deposit = previousLog.Deposit + trnsferData?.Deposit ?? 0,
                Withdrawal = previousLog.Withdrawal + trnsferData?.Withdrawal ?? 0,
                OnlinePlayer = onlineData?.PplNum ?? 0,
                OnlinePlayerMax = (previousLog.OnlinePlayer < (onlineData?.PplNum ?? 0)) ? (onlineData?.PplNum ?? 0) : previousLog.OnlinePlayer,
                PlayersInGame = gamePlayerData?.PlayPplNum ?? 0,
                PlayersInGameMax = (previousLog.PlayersInGame < (gamePlayerData?.PlayPplNum ?? 0)) ? (gamePlayerData?.PlayPplNum ?? 0) : previousLog.PlayersInGame,
                PublicSeaAgents = agentData.Where(x => x.PublicSeaJoin == 1).Count(),
                PublicSeaTables = publicSeaTablesCount,
                MarginAmount = agentData.Sum(x => x.Margin),
                AccountAmount = numberOfAccounts
            };

            return result;
        }

        private async Task GetDataTrendAsync(DashboardLog currentData, Filter filter)
        {
            var oneWkAgoData = await GetWeeksAgoSummaryAsync(filter, 1);
            var twoWksAgoData = await GetWeeksAgoSummaryAsync(filter, 2);

            var properties = new (Action<DataTrend> trendSetter, Action<long> growthSetter, long currentValue, long oneWkAgoValue, long twoWksAgoValue)[]
            {
                (trend => currentData.TotalProfitTrend = trend, value => currentData.TotalProfitGrowth = value, currentData.TotalProfit, oneWkAgoData.TotalProfit, twoWksAgoData.TotalProfit),
                (trend => currentData.MonthProfitTrend = trend, value => currentData.MonthProfitGrowth = value, currentData.MonthProfit, oneWkAgoData.MonthProfit, twoWksAgoData.MonthProfit),
                (trend => currentData.DepositTrend = trend, value => currentData.DepositAmountGrowth = value, currentData.Deposit, oneWkAgoData.Deposit, twoWksAgoData.Deposit),
                (trend => currentData.WithdrawTrend = trend, value => currentData.WithdrawAmountGrowth = value, currentData.Withdrawal, oneWkAgoData.Withdrawal, twoWksAgoData.Withdrawal),
                (trend => currentData.MarginAmountTrend = trend, value => currentData.MarginAmountGrowth = value, currentData.MarginAmount, oneWkAgoData.MarginAmount, twoWksAgoData.MarginAmount),
                (trend => currentData.RoundsTrend = trend, value => currentData.RoundsGrowth = value, currentData.Rounds, oneWkAgoData.Rounds, twoWksAgoData.Rounds),
                (trend => currentData.AgentsTrend = trend, value => currentData.AgentsGrowth = value, currentData.Agents, oneWkAgoData.Agents, twoWksAgoData.Agents),
                (trend => currentData.PlayersTrend = trend, value => currentData.PlayersGrowth = value, currentData.Players, oneWkAgoData.Players, twoWksAgoData.Players),
                (trend => currentData.PublicSeaAgentsTrend = trend, value => currentData.PublicSeaAgentsGrowth = value, currentData.PublicSeaAgents, oneWkAgoData.PublicSeaAgents, twoWksAgoData.PublicSeaAgents),
                (trend => currentData.PublicSeaTablesTrend = trend, value => currentData.PublicSeaTablesGrowth = value, currentData.PublicSeaTables, oneWkAgoData.PublicSeaTables, twoWksAgoData.PublicSeaTables),
                (trend => currentData.OnlinePlayerTrend = trend, value => currentData.OnlinePlayerIncrease = value, currentData.OnlinePlayer, currentData.OnlinePlayerMax, currentData.OnlinePlayerMax)
            };

            foreach (var (trendSetter, growthSetter, currentValue, oneWkAgoValue, twoWksAgoValue) in properties)
            {
                var (trend, growth) = GetGrowthInfo(currentValue, oneWkAgoValue, twoWksAgoValue);
                trendSetter(trend);
                growthSetter(growth);
            }
        }

        private (DataTrend, long) GetGrowthInfo(long currentValue, long past1WkValue, long past2WkValue)
        {
            var newValue = currentValue - past1WkValue;
            var oldValue = past1WkValue - past2WkValue;
            var growthValue = Math.Abs(newValue - oldValue);
            DataTrend trend = Formatter.GetDataTrend(newValue, oldValue);

            return (trend, growthValue);
        }
        #endregion

        #region Get Summary
        /// <summary>
        /// 取得前一個區間的彙總資料
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        private async Task<DashboardLog> GetPreviousSummaryAsync(Filter filter)
        {
            var previousFilter = _dashboardService.GetPreviousFilter(filter);

            var previousData = await _dashboardService.GetListAsync(previousFilter);

            return previousData ?? new DashboardLog();
        }

        private async Task<DashboardLog> GetWeeksAgoSummaryAsync(Filter filter, int weeks)
        {            
            int timeDifference = -7 * weeks;

            var previousFilter = _mapper.Map<Filter>(filter);
            previousFilter.StartDateTime = filter.StartDateTime.AddDays(timeDifference);
            previousFilter.EndDateTime = filter.EndDateTime.AddDays(timeDifference);

            return await _dashboardService.GetListAsync(previousFilter);
        }
        #endregion

        #region Get Query
        private (long MonthlyProfits, long DailyProfits) GetAgentProfit(Filter filter)
        {
            var collection = _mongoDb.GetCollection<AgentProfitSummary>();
            var filterBuilder = Builders<AgentProfitSummary>.Filter;

            var filters = new List<FilterDefinition<AgentProfitSummary>>
            {
                filterBuilder.Gte(x => x.StartDateTime, filter.StartDateTime.StartOfMonth()),
                filterBuilder.Lte(x => x.StartDateTime, filter.EndDateTime),
                filterBuilder.In(x => x.DateMode, new[] { "D", "M" }),
                filterBuilder.Eq(x => x.AgentId, filter.AgentId)
            };

            if (filter.AgentId == null)
                filters.Add(filterBuilder.Eq(x => x.GaId, filter.GaId));

            var filterDefinition = filterBuilder.And(filters);

            var profitList = collection.Find(filterDefinition)
                               .Project(x => new { x.DateMode, x.StartDateTime, x.AgentSplitGold })
                               .ToList();

            long monthlyProfits = profitList
                .FirstOrDefault(x => x.DateMode == "M")
                ?.AgentSplitGold ?? 0;

            long dailyProfits = profitList
                .Where(x => x.DateMode == "D")
                .OrderByDescending(x => x.StartDateTime)
                .Select(x => x.AgentSplitGold)
                .FirstOrDefault();

            return (monthlyProfits, dailyProfits);

        }

        private AgentTransferSummary GetAgentTransfer(Filter filter)
        {
            var collection = _mongoDb.GetCollection<AgentTransferSummary>();
            var filterBuilder = Builders<AgentTransferSummary>.Filter;

            var filters = new List<FilterDefinition<AgentTransferSummary>>
            {
                filterBuilder.Eq(x => x.StartDateTime, filter.StartDateTime),
                filterBuilder.Eq(x => x.DateMode, "D"),
                filterBuilder.Eq(x => x.AgentId, filter.AgentId)
            };

            if (filter.AgentId == null)
                filters.Add(filterBuilder.Eq(x => x.GaId, filter.GaId));

            var filterDefinition = filterBuilder.And(filters);

            return collection.Find(filterDefinition)
                             .Project(s => new AgentTransferSummary
                             {
                                 StartDateTime = s.StartDateTime,
                                 Deposit = s.Deposit,
                                 Withdrawal = s.Withdrawal
                             })
                             .FirstOrDefault() ?? new AgentTransferSummary();
        }

        private long GetRoundCount(Filter filter)
        {
            var collection = _mongoDb.GetCollection<RoundSeatLogSummary>();
            var filterBuilder = Builders<RoundSeatLogSummary>.Filter;

            var filters = new List<FilterDefinition<RoundSeatLogSummary>>
            {
                filterBuilder.Eq(x => x.StartDateTime, filter.StartDateTime),
                filterBuilder.Eq(x => x.DateMode, "D"),
                filterBuilder.Eq(x => x.AgentId, filter.AgentId)
            };

            if (filter.AgentId == null)
                filters.Add(filterBuilder.Eq(x => x.GaId, filter.GaId));

            var filterDefinition = filterBuilder.And(filters);

            return collection.Find(filterDefinition)
                             .Project(s => s.RoundCount)
                             .FirstOrDefault();
        }

        private long GetPublicSeaTablesCount(Filter filter)
        {
            var collection = _mongoDb.GetCollection<PublicSeaTables>();
            var filterBuilder = Builders<PublicSeaTables>.Filter;

            var filters = new List<FilterDefinition<PublicSeaTables>>();

            if (filter.GaId != null)
                filters.Add(filterBuilder.Eq(x => x.GaId, filter.GaId));

            if (filter.AgentId != null)
                filters.Add(filterBuilder.Eq(x => x.AgentId, filter.AgentId));

            var filterDefinition = filters.Any() ? filterBuilder.And(filters) : filterBuilder.Empty;

            return collection.Find(filterDefinition).ToEnumerable().Count();
        }

        private IEnumerable<AgentMargin> GetAgentData(Filter filter)
        {
            var collection = _mongoDb.GetCollection<AgentMargin>();
            var filterBuilder = Builders<AgentMargin>.Filter;
            var filters = new List<FilterDefinition<AgentMargin>>();

            if (filter.GaId != null)
                filters.Add(filterBuilder.Eq(x => x.GaId, filter.GaId));

            if (filter.AgentId != null)
                filters.Add(filterBuilder.Eq(x => (int)x.Pk, filter.AgentId));

            var filterDefinition = filters.Any() ? filterBuilder.And(filters) : filterBuilder.Empty;

            return collection.Find(filterDefinition).ToList();
        }

        private AgentOnlineLog GetAgentOnlineLog(Filter filter)
        {
            var collection = _mongoDb.GetCollection<AgentOnlineLog>();
            var filterBuilder = Builders<AgentOnlineLog>.Filter;

            var filters = new List<FilterDefinition<AgentOnlineLog>>
            {
                filterBuilder.Gte(x => x.CreateTime, filter.StartDateTime),
                filterBuilder.Lte(x => x.CreateTime, filter.EndDateTime)
            };

            if (filter.GaId != null)
                filters.Add(filterBuilder.Eq(x => x.GaId, filter.GaId));

            if (filter.AgentId != null)
                filters.Add(filterBuilder.Eq(x => x.AgentId, filter.AgentId));

            var filterDefinition = filterBuilder.And(filters);
            var dataList = collection.Find(filterDefinition).ToList();

            var result = dataList.GroupBy(g => g.CreateTime)
                                 .Select(s => new AgentOnlineLog
                                 {
                                     CreateTime = s.Key,
                                     PplNum = s.Sum(x => x.PplNum),
                                     PlayPplNum = s.Sum(x => x.PlayPplNum)
                                 })
                                 .OrderByDescending(o => o.CreateTime)
                                 .FirstOrDefault();

            return result ?? new AgentOnlineLog();
        }

        private OnlineLog GetOnlineLog(Filter filter)
        {
            var collection = _mongoDb.GetCollection<OnlineLog>();

            var filterBuilder = Builders<OnlineLog>.Filter;

            var filterDefinition = filterBuilder.And(
                filterBuilder.Gte(x => x.CreateTime, filter.StartDateTime),
                filterBuilder.Lte(x => x.CreateTime, filter.EndDateTime)
            );

            var query = collection.Find(filterDefinition)
                          .SortByDescending(x => x.CreateTime)
                          .FirstOrDefault();

            return query ?? new OnlineLog();
        }

        private int GetAccountAmount(Filter filter)
        {
            return _accountService.GetAccountAmount(filter.GaId, filter.AgentId);
        }

        #endregion
    }
}
