using AutoMapper;
using Dapper;
using Microsoft.Extensions.Localization;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request.TableProfitLog;
using Poker.CMS.Report.Api.Models.Api.Response.TableProfitLog;
using Poker.CMS.Report.Domain.Helpers.Interface;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using ApiResponse = Poker.CMS.Report.Api.Models.Api.Response.TableProfitLog;
using DbModel = Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Filter = Poker.CMS.Report.Domain.DTOs.TableProfitLog.Filter;
using SummaryData = Poker.CMS.Report.Domain.DTOs.TableProfitLog.SummaryData;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    /// <summary>
    /// Table Profit Log Application Service
    /// </summary>
    /// <seealso cref="ITableProfitLogAppService" />
    public class TableProfitLogAppService(
        IReportService<DbModel.TableProfitLog, DbModel.TableProfitLogSummary, Filter, SummaryData> reportService,
        ILinqListHelper<DbModel.TableProfitLog, ApiResponse.TableProfitLog> listService,
        IMigrateProcessorEndTime<DbModel.RoundProfitLog> migrateProcessor,
        IMigrateTableProfitLogService migrateTableProfitLogService,
        IStringLocalizer localizer,
        IMapper mapper,
        IFilterFactory<Filter, ApiResponse.TableProfitLog> filterFactory
        ) : ITableProfitLogAppService
    {
        #region Migrate to MongoDB

        public async Task<long> Migrate(DateTime endTime)
        {
            var result = await migrateProcessor.MigrateListAsync(endTime);

            if (result.RecordCount > 0)
            {
                await migrateTableProfitLogService.MigrateAsync(DateTime.Today);

                await reportService.MigrateRealtimeSummaryAsync();
            }

            return result.RecordCount;
        }

        /// <summary>
        /// 更新上個月的彙總
        /// </summary>
        public async Task UpdateSummaryLastMonthAsync()
        {
            await reportService.UpsertAsync(QueryDateMode.LastMonth);
        }

        /// <summary>
        /// 更新上週的彙總
        /// </summary>
        public async Task UpdateSummaryLastWeekAsync()
        {
            await reportService.UpsertAsync(QueryDateMode.LastWeek);
        }

        /// <summary>
        /// 更新昨日彙總
        /// </summary>
        public async Task UpdateSummaryYesterdayAsync()
        {
            await reportService.UpsertAsync(QueryDateMode.Yesterday);
        }

        #endregion Migrate to MongoDB

        #region Get List

        /// <summary>
        /// 取得列表與匯總資料 V2
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<TableProfitLogResponse> GetList(QueryTableProfitLog query)
        {
            var filter = filterFactory.CreateEndTimeNoLimit(query);
            var response = await GenerateListAsync(filter);
            return response;
        }

        private async Task<TableProfitLogResponse> GenerateListAsync(Filter filter)
        {
            IEnumerable<DbModel.TableProfitLog> data = await reportService.GetListNoPageAsync(filter);

            var result = await SumTableProfitLog(data);
            var totalCount = result.Count();

            var sorted = listService.Sort(result, filter.SortDTO);
            var paged = listService.Page(sorted, filter.SortDTO);

            var apiList = ConvertToApiRecord(paged);

            var summary = await reportService.GetSummaryAsync(filter);

            return new TableProfitLogResponse
            {
                RecordsTotal = (int)totalCount,
                Data = apiList.AsList(),
                Msg = totalCount == 0 ? localizer["No Data"] : string.Empty,
                Summary = ConvertToApiSummary(summary)
            };
        }

        private async Task<IQueryable<DbModel.TableProfitLog>> SumTableProfitLog(IEnumerable<DbModel.TableProfitLog> data)
        {
            var result = data
                .GroupBy(r => new { r.TableId, r.GameNickname, r.AgentId, r.RuleLv, r.IsPublic, r.SeaType, r.CreateTime })
                .Select(g => new DbModel.TableProfitLog
                {
                    TableId = g.Key.TableId,
                    AgentName = g.First().AgentName,
                    GameNickname = g.Key.GameNickname,
                    RuleLv = g.Key.RuleLv,
                    SeaType = g.Key.SeaType,
                    IsPublic = g.Key.IsPublic,
                    CreateTime = g.Key.CreateTime,
                    MaxPlayer = g.First().MaxPlayer,
                    GoldType = g.First().GoldType,
                    AnteGold = g.First().AnteGold,
                    SbGold = g.First().SbGold,
                    BbGold = g.First().BbGold,
                    MinBuyGold = g.First().MinBuyGold,
                    MaxBuyGold = g.First().MaxBuyGold,
                    Rake = g.First().Rake,
                    MaxRakeGold = g.First().MaxRakeGold,
                    MaxRakeGold4 = g.First().MaxRakeGold4,
                    RoundCount = g.Sum(s => s.RoundCount),
                    PotsAllGold = g.Sum(s => s.PotsAllGold),
                    AgentSplitGold = g.Sum(s => s.AgentSplitGold),
                    RakeGold = g.Sum(s => s.RakeGold)
                }).AsQueryable();

            return result;
        }

        private IEnumerable<ApiResponse.TableProfitLog> ConvertToApiRecord(IEnumerable<DbModel.TableProfitLog> pageResultList)
        {
            var list = pageResultList.Select(r => new ApiResponse.TableProfitLog
            {
                TableId = r.TableId,
                AgentName = r.AgentName,
                GameNickname = r.GameNickname,
                RuleLv = r.RuleLv,
                SeaType = r.SeaType,
                IsPublic = r.IsPublic,
                CreateTime = Formatter.GetLocalDateTime(r.CreateTime),
                MaxPlayer = r.MaxPlayer,
                GoldType = r.GoldType,
                AnteGold = Formatter.GetAmount(r.AnteGold),
                SbGold = Formatter.GetAmount(r.SbGold),
                BbGold = Formatter.GetAmount(r.BbGold),
                MinBuyGold = Formatter.GetAmount(r.MinBuyGold),
                MaxBuyGold = Formatter.GetAmount(r.MaxBuyGold),
                Rake = Formatter.GetPercentage(r.Rake),
                MaxRakeGold = $"{Formatter.GetAmount(r.MaxRakeGold)}/{Formatter.GetAmount(r.MaxRakeGold4)}",
                AgentSplitGold = Formatter.GetAmount(r.AgentSplitGold),
                RoundCount = r.RoundCount,
                PotsAllGold = Formatter.GetAmount(r.PotsAllGold),
                RakeGold = Formatter.GetAmount(r.RakeGold),
                Currency = localizer["USD"],
                RuleLvName = ((RuleLevel)r.RuleLv).GetText(),
                SeaTypeName = ((SeaType)r.SeaType).GetText(),
                TableTypeName = ((TableType)r.IsPublic).GetText()
            });

            return list;
        }

        private ApiResponse.TableProfitLogSummary ConvertToApiSummary(DbModel.TableProfitLogSummary summary)
        {
            return new ApiResponse.TableProfitLogSummary
            {
                //總牌桌數 & 投注額
                TotalNumberOfTables = summary.TotalNumberOfTables,
                PublicTables = summary.PublicTables,
                PrivateTables = summary.PrivateTables,
                TotalBettingAmount = Formatter.GetAmount(summary.TotalBettingAmount),
                PublicAmount = Formatter.GetAmount(summary.PublicAmount),
                PrivateAmount = Formatter.GetAmount(summary.PrivateAmount),
                //長牌桌數 & 投注額
                TotalNumberOfNlhTables = summary.TotalNumberOfNlhTables,
                PublicNlhTables = summary.PublicNlhTables,
                PrivateNlhTables = summary.PrivateNlhTables,
                TotalBettingNlhAmount = Formatter.GetAmount(summary.TotalBettingNlhAmount),
                PublicNlhAmount = Formatter.GetAmount(summary.PublicNlhAmount),
                PrivateNlhAmount = Formatter.GetAmount(summary.PrivateNlhAmount),
                //短牌桌數 & 投注額
                TotalNumberOfSixTables = summary.TotalNumberOfSixTables,
                PublicSixTables = summary.PublicSixTables,
                PrivateSixTables = summary.PrivateSixTables,
                TotalBettingSixAmount = Formatter.GetAmount(summary.TotalBettingSixAmount),
                PublicSixAmount = Formatter.GetAmount(summary.PublicSixAmount),
                PrivateSixAmount = Formatter.GetAmount(summary.PrivateSixAmount),
                //奧馬哈桌數 & 投注額
                TotalNumberOfPloTables = summary.TotalNumberOfPloTables,
                PublicPloTables = summary.PublicPloTables,
                PrivatePloTables = summary.PrivatePloTables,
                TotalBettingPloAmount = Formatter.GetAmount(summary.TotalBettingPloAmount),
                PublicPloAmount = Formatter.GetAmount(summary.PublicPloAmount),
                PrivatePloAmount = Formatter.GetAmount(summary.PrivatePloAmount),
                //全押棄牌長牌桌數 & 投注額
                TotalNumberOfAoFNLHTables = summary.TotalNumberOfAoFNLHTables,
                PublicAoFNLHTables = summary.PublicAoFNLHTables,
                PrivateAoFNLHTables = summary.PrivateAoFNLHTables,
                TotalBettingAoFNLHAmount = Formatter.GetAmount(summary.TotalBettingAoFNLHAmount),
                PublicAoFNLHAmount = Formatter.GetAmount(summary.PublicAoFNLHAmount),
                PrivateAoFNLHAmount = Formatter.GetAmount(summary.PrivateAoFNLHAmount),
                //全押棄牌奧馬哈桌數 & 投注額
                TotalNumberOfAoFPLOTables = summary.TotalNumberOfAoFPLOTables,
                PublicAoFPLOTables = summary.PublicAoFPLOTables,
                PrivateAoFPLOTables = summary.PrivateAoFPLOTables,
                TotalBettingAoFPLOAmount = Formatter.GetAmount(summary.TotalBettingAoFPLOAmount),
                PublicAoFPLOAmount = Formatter.GetAmount(summary.PublicAoFPLOAmount),
                PrivateAoFPLOAmount = Formatter.GetAmount(summary.PrivateAoFPLOAmount)
            };
        }

        #endregion Get List
    }
}