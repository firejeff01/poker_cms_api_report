using AutoMapper;
using Microsoft.Extensions.Localization;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request.Dashboard;
using Poker.CMS.Report.Api.Models.Api.Response.Dashboard;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using ApiResponse = Poker.CMS.Report.Api.Models.Api.Response.Dashboard;
using Filter = Poker.CMS.Report.Domain.DTOs.DashboardLog.Filter;
using MongoDBData = Poker.CMS.Report.Infrastructure.Entities.MongoDB;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    /// <summary>
    /// 首頁儀錶板
    /// </summary>
    public class DashboardAppService(
        IMapper mapper,
        IStringLocalizer localizer,
        IDashboardService dashboardService,
        IMigrateDashboardService migrateDashboardService,
        IMigrateGameProportionService migrateGameProportionService,
        IMigratePublicSeaTablesService migratePublicSeaTablesService,
        IMigrateAgentMarginService migrateAgentMarginProcessor,
        IMigrateProcessorEndTime<MongoDBData.AgentOnlineLog> migrateAgentOnlineLogProcessor,
        IMigrateProcessorEndTime<MongoDBData.OnlineLog> migrateOnlineLogProcessor
        ) : IDashboardAppService
    {
        private DateTime endTime = DateTime.Now;

        #region Migrate to MongoDB
        public async Task Migrate()
        {
            await migratePublicSeaTablesService.MigrateAsync();
            await migrateAgentMarginProcessor.MigrateListAsync();
            await migrateAgentOnlineLogProcessor.MigrateListAsync(endTime);
            await migrateOnlineLogProcessor.MigrateListAsync(endTime);
            await migrateDashboardService.MigrateRealtimeSummaryAsync();
            await migrateGameProportionService.MigrateRealtimeSummaryAsync();
        }

        /// <summary>
        /// 更新昨日彙總
        /// </summary>
        public async Task UpdateSummaryYesterdayAsync()
        {
            await migrateDashboardService.UpsertAsync();
            await migrateGameProportionService.UpsertAsync();
        }
        #endregion Migrate to MongoDB

        #region Get Response Data
        //public async Task<DashboardResponse> GetList(QueryDashboard query)
        //{
        //    var filter = mapper.Map<Filter>(query);
        //    return await GenerateListAsync(filter);
        //}

        public async Task<DashboardResponse> GetList(QueryDashboard query)
        {
            var filter = mapper.Map<Filter>(query);
            return await GenerateListAsync(filter);
        }

        private async Task<DashboardResponse> GenerateListAsync(Filter filter)
        {
            var response = new DashboardResponse();

            MongoDBData.DashboardLog data = await dashboardService.GetListAsync(filter);

            if (data is null)
            {
                response.Msg = localizer["No Data"];
            }
            else
            {
                response.Data = await ConvertToApiRecord(filter);
            }
            return response;
        }

        private async Task<ApiResponse.DashboardLog> ConvertToApiRecord(Filter filter)
        {
            var data = await dashboardService.GetListAsync(filter);

            string FormatAmount(long? value) => $"${Formatter.GetAmount(value ?? 0)}";

            var result = new ApiResponse.DashboardLog
            {
                TotalProfit = FormatAmount(data.TotalProfit),
                TotalProfitGrowth = FormatAmount(data.TotalProfitGrowth),
                TotalProfitTrend = data.TotalProfitTrend,
                MonthProfit = FormatAmount(data.MonthProfit),
                MonthProfitGrowth = FormatAmount(data.MonthProfitGrowth),
                MonthProfitTrend = data.MonthProfitTrend,
                Rounds = FormatNumber(data?.Rounds ?? 0),
                RoundsGrowth = FormatNumber(data?.RoundsGrowth ?? 0),
                RoundsTrend = data.RoundsTrend,
                Agents = FormatNumber(data?.Agents ?? 0),
                AgentsGrowth = FormatNumber(data?.AgentsGrowth ?? 0),
                AgentsTrend = data.AgentsTrend,
                Players = FormatNumber(data?.Players ?? 0),
                PlayersGrowth = FormatNumber(data?.PlayersGrowth ?? 0),
                PlayersTrend = data.PlayersTrend,
                PlayersInGame = FormatNumber(data?.PlayersInGame ?? 0),
                PlayersInGameMax = FormatNumber(data?.PlayersInGameMax ?? 0),
                DepositAmount = FormatAmount(data.Deposit),
                DepositAmountGrowth = FormatAmount(data.DepositAmountGrowth),
                DepositTrend = data.DepositTrend,
                WithdrawAmount = FormatAmount(Math.Abs(data?.Withdrawal ?? 0)),
                WithdrawAmountGrowth = FormatAmount(data.WithdrawAmountGrowth),
                WithdrawTrend = data.WithdrawTrend,
                OnlinePlayer = FormatNumber(data?.OnlinePlayer ?? 0),
                OnlinePlayerMax = FormatNumber(data?.OnlinePlayerMax ?? 0),
                OnlinePlayerIncrease = FormatNumber(data?.OnlinePlayerIncrease ?? 0),
                OnlinePlayerTrend = data.OnlinePlayerTrend,
                PublicSeaAgents = FormatNumber(data?.PublicSeaAgents ?? 0),
                PublicSeaAgentsGrowth = FormatNumber(data?.PublicSeaAgentsGrowth ?? 0),
                PublicSeaAgentsTrend = data.PublicSeaAgentsTrend,
                PublicSeaPlayers = FormatNumber(data?.PublicSeaTables ?? 0),
                PublicSeaPlayersGrowth = FormatNumber(data?.PublicSeaTablesGrowth ?? 0),
                PublicSeaPlayersTrend = data.PublicSeaTablesTrend,
                MarginAmount = FormatAmount(data.MarginAmount),
                MarginAmountGrowth = FormatAmount(data.MarginAmountGrowth),
                MarginAmountTrend = data.MarginAmountTrend,
                GameProportions = ConvertToApiRecord(await dashboardService.GetGamesProportion(filter)),
                AccountAmount = FormatNumber(data?.AccountAmount ?? 0)
            };

            return result;
        }

        private List<List<string>> ConvertToApiRecord(GamesProportion data)
        {
            return new List<List<string>>
            {
                new() { "NLH", data.NLHPercent },
                new() { "6+", data.SixPlusPercent },
                new() { "PLO", data.PLOPercent },
                new() { "AOF-NLH", data.AoFNLHPercent },
                new() { "AOF-PLO", data.AoFPLOPercent }
            };
        }

        private string FormatNumber(long? value)
        {
            return (value ?? 0).ToString("N0");
        }
        #endregion Get Response Data
    }
}
