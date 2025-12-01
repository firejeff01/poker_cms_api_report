using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.Models;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.ReportFactory.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Filter = Poker.CMS.Report.Domain.DTOs.TableProfitLog.Filter;
using SummaryData = Poker.CMS.Report.Domain.DTOs.TableProfitLog.SummaryData;

namespace Poker.CMS.Report.Domain.Services.ReportFactory
{
    public class TableProfitLogService : IReportFactory<TableProfitLog, Filter, SummaryData>
    {
        private readonly IMongoDbRepository _mongoDb;
        private readonly User _user;

        public TableProfitLogService(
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
        public FilterDefinition<TableProfitLog> GetFilterDefinition(Filter filter)
        {
            var filterBuilder = Builders<TableProfitLog>.Filter;

            var filters = filterBuilder.Gte(x => x.StartDateTime, filter.StartDateTime) &
                          filterBuilder.Lte(x => x.EndDateTime, filter.EndDateTime);

            if (filter.IsPublic != null)
            {
                filters &= filterBuilder.Eq(x => x.IsPublic, filter.IsPublic);
            }

            if (filter.SeaType != null)
            {
                filters &= filterBuilder.Eq(x => x.SeaType, (int)filter.SeaType);
            }

            if (filter.RuleLv != null)
            {
                filters &= filterBuilder.Eq(x => x.RuleLv, filter.RuleLv);
            }

            if (filter.ServerId != null)
            {
                filters &= filterBuilder.Eq(x => x.ServerId, (int)filter.ServerId);
            }

            if (!string.IsNullOrEmpty(filter.Search))
            {
                var searchFilter = new List<FilterDefinition<TableProfitLog>>();

                var isTableId = long.TryParse(filter.Search, out long tableId);
                if (isTableId)
                {
                    searchFilter.Add(filterBuilder.Eq(x => x.TableId, tableId));
                }

                searchFilter.Add(filterBuilder.Eq(x => x.AgentName, filter.Search));

                var finalFilter = searchFilter.Count > 1 ? filterBuilder.Or(searchFilter) : searchFilter.First();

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

            if (filter.IsPublic != null)
                return false;

            if (filter.SeaType != null)
                return false;

            if (filter.RuleLv != null)
                return false;

            if (filter.ServerId != null)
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
            var collection = _mongoDb.GetCollection<TableProfitLog>();
            var matchFilter = GetFilterDefinition(filter);

            var find = collection.Find(matchFilter);
            if (await find.AnyAsync())
            {
                var pipeline = new EmptyPipelineDefinition<TableProfitLog>()
                    .Match(matchFilter)
                    .Group(r => new
                    {
                        r.ServerId,
                        r.SeaType,
                        r.CreateTime,
                        r.TableId
                    },
                        g => new
                        {
                            g.Key.ServerId,
                            g.Key.SeaType,
                            TablesNumber = g.Select(t => t.TableId).Distinct().Count(),
                            BettingAmount = g.Sum(t => t.PotsAllGold)
                        })
                    .Group(g => 1,
                        gg => new SummaryData
                        {
                            //總牌桌數 & 投注額
                            TotalNumberOfTables = gg.Sum(t => t.TablesNumber),
                            PublicTables = gg.Where(y => y.SeaType == (int)SeaType.PublicSea).Sum(t => t.TablesNumber),
                            PrivateTables = gg.Where(y => y.SeaType == (int)SeaType.PrivateSea).Sum(t => t.TablesNumber),
                            TotalBettingAmount = gg.Sum(t => t.BettingAmount),
                            PublicAmount = gg.Where(y => y.SeaType == (int)SeaType.PublicSea).Sum(t => t.BettingAmount),
                            PrivateAmount = gg.Where(y => y.SeaType == (int)SeaType.PrivateSea).Sum(t => t.BettingAmount),
                            //長牌桌數 & 投注額
                            TotalNumberOfNlhTables = gg.Where(y => y.ServerId == (int)ServerId.NLH).Sum(t => t.TablesNumber),
                            PublicNlhTables = gg.Where(y => y.ServerId == (int)ServerId.NLH && y.SeaType == (int)SeaType.PublicSea).Sum(t => t.TablesNumber),
                            PrivateNlhTables = gg.Where(y => y.ServerId == (int)ServerId.NLH && y.SeaType == (int)SeaType.PrivateSea).Sum(t => t.TablesNumber),
                            TotalBettingNlhAmount = gg.Where(y => y.ServerId == (int)ServerId.NLH).Sum(t => t.BettingAmount),
                            PublicNlhAmount = gg.Where(y => y.ServerId == (int)ServerId.NLH && y.SeaType == (int)SeaType.PublicSea).Sum(t => t.BettingAmount),
                            PrivateNlhAmount = gg.Where(y => y.ServerId == (int)ServerId.NLH && y.SeaType == (int)SeaType.PrivateSea).Sum(t => t.BettingAmount),
                            //短牌桌數 & 投注額
                            TotalNumberOfSixTables = gg.Where(y => y.ServerId == (int)ServerId.SixPlus).Sum(t => t.TablesNumber),
                            PublicSixTables = gg.Where(y => y.ServerId == (int)ServerId.SixPlus && y.SeaType == (int)SeaType.PublicSea).Sum(t => t.TablesNumber),
                            PrivateSixTables = gg.Where(y => y.ServerId == (int)ServerId.SixPlus && y.SeaType == (int)SeaType.PrivateSea).Sum(t => t.TablesNumber),
                            TotalBettingSixAmount = gg.Where(y => y.ServerId == (int)ServerId.SixPlus).Sum(t => t.BettingAmount),
                            PublicSixAmount = gg.Where(y => y.ServerId == (int)ServerId.SixPlus && y.SeaType == (int)SeaType.PublicSea).Sum(t => t.BettingAmount),
                            PrivateSixAmount = gg.Where(y => y.ServerId == (int)ServerId.SixPlus && y.SeaType == (int)SeaType.PrivateSea).Sum(t => t.BettingAmount),
                            //奧馬哈桌數 & 投注額
                            TotalNumberOfPloTables = gg.Where(y => y.ServerId == (int)ServerId.PLO).Sum(t => t.TablesNumber),
                            PublicPloTables = gg.Where(y => y.ServerId == (int)ServerId.PLO && y.SeaType == (int)SeaType.PublicSea).Sum(t => t.TablesNumber),
                            PrivatePloTables = gg.Where(y => y.ServerId == (int)ServerId.PLO && y.SeaType == (int)SeaType.PrivateSea).Sum(t => t.TablesNumber),
                            TotalBettingPloAmount = gg.Where(y => y.ServerId == (int)ServerId.PLO).Sum(t => t.BettingAmount),
                            PublicPloAmount = gg.Where(y => y.ServerId == (int)ServerId.PLO && y.SeaType == (int)SeaType.PublicSea).Sum(t => t.BettingAmount),
                            PrivatePloAmount = gg.Where(y => y.ServerId == (int)ServerId.PLO && y.SeaType == (int)SeaType.PrivateSea).Sum(t => t.BettingAmount),
                            //全押棄牌長牌桌數 & 投注額
                            TotalNumberOfAoFNLHTables = gg.Where(y => y.ServerId == (int)ServerId.AoFNLH).Sum(t => t.TablesNumber),
                            PublicAoFNLHTables = gg.Where(y => y.ServerId == (int)ServerId.AoFNLH && y.SeaType == (int)SeaType.PublicSea).Sum(t => t.TablesNumber),
                            PrivateAoFNLHTables = gg.Where(y => y.ServerId == (int)ServerId.AoFNLH && y.SeaType == (int)SeaType.PrivateSea).Sum(t => t.TablesNumber),
                            TotalBettingAoFNLHAmount = gg.Where(y => y.ServerId == (int)ServerId.AoFNLH).Sum(t => t.BettingAmount),
                            PublicAoFNLHAmount = gg.Where(y => y.ServerId == (int)ServerId.AoFNLH && y.SeaType == (int)SeaType.PublicSea).Sum(t => t.BettingAmount),
                            PrivateAoFNLHAmount = gg.Where(y => y.ServerId == (int)ServerId.AoFNLH && y.SeaType == (int)SeaType.PrivateSea).Sum(t => t.BettingAmount),
                            //全押棄牌奧馬哈桌數 & 投注額
                            TotalNumberOfAoFPLOTables = gg.Where(y => y.ServerId == (int)ServerId.AoFPLO).Sum(t => t.TablesNumber),
                            PublicAoFPLOTables = gg.Where(y => y.ServerId == (int)ServerId.AoFPLO && y.SeaType == (int)SeaType.PublicSea).Sum(t => t.TablesNumber),
                            PrivateAoFPLOTables = gg.Where(y => y.ServerId == (int)ServerId.AoFPLO && y.SeaType == (int)SeaType.PrivateSea).Sum(t => t.TablesNumber),
                            TotalBettingAoFPLOAmount = gg.Where(y => y.ServerId == (int)ServerId.AoFPLO).Sum(t => t.BettingAmount),
                            PublicAoFPLOAmount = gg.Where(y => y.ServerId == (int)ServerId.AoFPLO && y.SeaType == (int)SeaType.PublicSea).Sum(t => t.BettingAmount),
                            PrivateAoFPLOAmount = gg.Where(y => y.ServerId == (int)ServerId.AoFPLO && y.SeaType == (int)SeaType.PrivateSea).Sum(t => t.BettingAmount),
                        });

                return await collection.Aggregate(pipeline).FirstOrDefaultAsync();
            }

            return new SummaryData();
        }
    }
}
