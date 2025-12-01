using System;
using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.CupAgentProfit;
using Poker.CMS.Report.Domain.Models;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.ReportFactory.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using CupAgentProfitEntity = Poker.CMS.Report.Infrastructure.Entities.MongoDB.CupAgentProfit;
using CupPlayerProfitEntity = Poker.CMS.Report.Infrastructure.Entities.MongoDB.CupPlayerProfit;

namespace Poker.CMS.Report.Domain.Services.ReportFactory
{
    /// <summary>
    /// 賽事盈虧 Service
    /// </summary>
    public class CupAgentProfitService :
        IReportFactory<CupAgentProfitEntity, Filter, SummaryData>,
        IFilterDefinitionFactory<CupAgentProfitEntity, Filter>
    {
        private readonly IMongoDbRepository _mongoRepo;
        private readonly User _user;

        public CupAgentProfitService(
            IMongoDbRepository mongoRepo,
            ICurrentUserService userService)
        {
            _mongoRepo = mongoRepo;
            _user = userService.User;
        }

        /// <summary>
        /// 根據查詢條件取得加總後的數據
        /// </summary>
        public async Task<SummaryData> GetAggregatedSummaryAsync(Filter filter)
        {
            var collection = _mongoRepo.GetCollection<CupAgentProfitEntity>();

            var matchFilter = GetFilterDefinition(filter);

            var find = await collection.FindAsync(matchFilter);
            if (!await find.AnyAsync())
            {
                return new SummaryData();
            }

            var pipeline = new EmptyPipelineDefinition<CupAgentProfitEntity>()
                .Match(matchFilter)
                .Group(r => 1,
                    g => new SummaryData
                    {
                        TotalPlayer = g.Sum(x => x.AllPlayer),
                        TotalBuyIn = g.Sum(x => x.BuyInPpl),
                        TotalGold = g.Sum(x => x.TotalGold),
                        // TotalBonus 不應在此加總，應依 CupRuleId 分組後再彙總各錦標賽的 TotalBonus
                        TotalBonus = 0,
                        // TotalMinBonus 不應在此加總，應依 CupRuleId 分組後再彙總各錦標賽的 TotalMinBonus
                        TotalMinBonus = 0,
                        TotalAgentIncome = g.Sum(x => x.AgentIncome),
                        TotalAgentPayout = g.Sum(x => x.AgentPayout),
                        TotalGameDevIncome = g.Sum(x => x.TotalGameDevIncome)
                    }
                );

            var summary = await collection.Aggregate(pipeline).FirstOrDefaultAsync() ?? new SummaryData();

            // 以 cup_player_profit 為基準計算去重玩家數 (依相同篩選條件)
            var cupPlayerCollection = _mongoRepo.GetCollection<CupPlayerProfitEntity>();
            var cupPlayerFilter = GetCupPlayerFilterDefinition(filter);
            var distinctUidsCursor = await cupPlayerCollection.DistinctAsync<long>("uid", cupPlayerFilter);
            var distinctUids = await distinctUidsCursor.ToListAsync();
            summary.TotalPlayer = distinctUids.Count;

            // 依 CupRuleId 分組後再彙總，覆寫需要以 CupRuleId 區分的加總欄位
            var cupRuleDistinctSums = await collection.Aggregate()
                .Match(matchFilter)
                .Group(x => x.CupRuleId, g => new
                {
                    TotalPlayer = g.Sum(x => x.AllPlayer),
                    TotalBuyIn = g.Sum(x => x.BuyInPpl),
                    // 取得每個 CupRuleId 的代表值
                    TotalBuyGold = g.Max(x => x.TotalBuyGold),
                    MinBonus = g.Max(x => x.MinBonus),
                    // 如果 TotalBuyGold > MinBonus，需要加總 TotalActualBonus；否則只取 MinBonus
                    TotalActualBonus = g.Sum(x => x.TotalActualBonus)
                })
                .Project(x => new
                {
                    x.TotalPlayer,
                    x.TotalBuyIn,
                    // 如果 TotalBuyGold > MinBonus，使用加總的 TotalActualBonus；否則使用 MinBonus
                    TotalBonus = x.TotalBuyGold > x.MinBonus ? x.TotalActualBonus : x.MinBonus,
                    TotalMinBonus = x.MinBonus
                })
                .Group(_ => 1, g => new
                {
                    TotalPlayer = g.Sum(x => x.TotalPlayer),
                    TotalBuyIn = g.Sum(x => x.TotalBuyIn),
                    TotalBonus = g.Sum(x => x.TotalBonus),
                    TotalMinBonus = g.Sum(x => x.TotalMinBonus)
                })
                .FirstOrDefaultAsync();

            if (cupRuleDistinctSums != null)
            {
                // TotalPlayer 已改為來自 cup_player_profit 的唯一玩家數
                summary.TotalBuyIn = cupRuleDistinctSums.TotalBuyIn;
                summary.TotalBonus = cupRuleDistinctSums.TotalBonus;
                summary.TotalMinBonus = cupRuleDistinctSums.TotalMinBonus;
            }

            summary.TotalAgentActualIncome = summary.TotalAgentIncome - Math.Abs(summary.TotalAgentPayout);
            return summary;
        }

        /// <summary>
        /// 依據查詢條件取得 MongoDB 過濾條件
        /// </summary>
        public FilterDefinition<CupAgentProfitEntity> GetFilterDefinition(Filter filter)
        {
            var filterBuilder = Builders<CupAgentProfitEntity>.Filter;

            // 當指定了 CupRuleId 時，如果時間範圍是預設值（今天），使用更寬鬆的時間範圍
            var startDateTime = filter.StartDateTime;
            var endDateTime = filter.EndDateTime;
            
            if (filter.CupRuleId.HasValue)
            {
                var today = DateTime.Today;
                
                // 如果時間範圍是預設值（今天），使用更寬鬆的時間範圍（過去10年到未來10年）
                if (filter.StartDateTime.Date == today && filter.EndDateTime.Date == today)
                {
                    startDateTime = DateTime.Today.AddYears(-10);
                    endDateTime = DateTime.Today.AddYears(10);
                }
            }

            var filters = filterBuilder.Gte(x => x.EndTime, startDateTime) &
                          filterBuilder.Lte(x => x.EndTime, endDateTime);

            if (filter.CupRuleId.HasValue)
            {
                filters &= filterBuilder.Eq(x => x.CupRuleId, filter.CupRuleId.Value);
            }

            if (filter.ServerId.HasValue)
            {
                filters &= filterBuilder.Eq(x => x.ServerId, filter.ServerId.Value);
            }

            if (filter.Type.HasValue)
            {
                if (filter.Type.Value == CupType.Guaranteed)
                {
                    // 類型為保底時，同時包含 MinBonus > 0 的資料
                    var typeEq = filterBuilder.Eq(x => x.Type, filter.Type.Value);
                    var minBonusGtZero = filterBuilder.Gt(x => x.MinBonus, 0);
                    filters &= filterBuilder.Or(typeEq, minBonusGtZero);
                }
                else
                {
                    filters &= filterBuilder.Eq(x => x.Type, filter.Type.Value);
                }
            }

            if (!string.IsNullOrEmpty(filter.Search))
            {
                var regex = new MongoDB.Bson.BsonRegularExpression(filter.Search, "i");
                var nameFilter = filterBuilder.Regex(x => x.Name, regex);
                var agentNameFilter = filterBuilder.Regex(x => x.AgentName, regex);
                filters &= filterBuilder.Or(nameFilter, agentNameFilter);
            }


            if (_user.IsAuthenticated)
            {
                if (_user.Role == Role.Agent && _user.AgentId.HasValue)
                    filters &= filterBuilder.Eq(x => x.AgentId, _user.AgentId.Value);
                else if (_user.Role == Role.GA && _user.GaId.HasValue)
                    filters &= filterBuilder.Eq(x => x.AgentId, _user.GaId.Value); // 若資料有 GaId 欄位可改為對應欄位
            }
            else
            {
                if (filter.AgentId != null)
                    filters &= filterBuilder.Eq(x => x.AgentId, filter.AgentId);
            }

            return filters;
        }

        private FilterDefinition<CupPlayerProfitEntity> GetCupPlayerFilterDefinition(Filter filter)
        {
            var filterBuilder = Builders<CupPlayerProfitEntity>.Filter;

            var filters = filterBuilder.Gte(x => x.EndTime, filter.StartDateTime) &
                          filterBuilder.Lte(x => x.EndTime, filter.EndDateTime);

            if (filter.CupRuleId.HasValue)
            {
                filters &= filterBuilder.Eq(x => x.CupRuleId, filter.CupRuleId.Value);
            }

            if (filter.ServerId.HasValue)
            {
                filters &= filterBuilder.Eq(x => x.ServerId, filter.ServerId.Value);
            }

            if (filter.Type.HasValue)
            {
                if (filter.Type.Value == CupType.Guaranteed)
                {
                    var typeEq = filterBuilder.Eq(x => x.Type, filter.Type.Value);
                    var minBonusGtZero = filterBuilder.Gt(x => x.MinBonus, 0);
                    filters &= filterBuilder.Or(typeEq, minBonusGtZero);
                }
                else
                {
                    filters &= filterBuilder.Eq(x => x.Type, filter.Type.Value);
                }
            }

            if (!string.IsNullOrEmpty(filter.Search))
            {
                var regex = new MongoDB.Bson.BsonRegularExpression(filter.Search, "i");
                var nameFilter = filterBuilder.Regex(x => x.Name, regex);
                var agentNameFilter = filterBuilder.Regex(x => x.AgentName, regex);
                filters &= filterBuilder.Or(nameFilter, agentNameFilter);
            }

            if (_user.IsAuthenticated)
            {
                if (_user.Role == Role.Agent && _user.AgentId.HasValue)
                    filters &= filterBuilder.Eq(x => x.AgentId, _user.AgentId.Value);
                else if (_user.Role == Role.GA && _user.GaId.HasValue)
                    filters &= filterBuilder.Eq(x => x.AgentId, _user.GaId.Value);
            }

            return filters;
        }

        /// <summary>
        /// 是否可直接從 Mongo 聚合取 Summary（有 Search 時避免）
        /// </summary>
        public bool CanRetrieveSummaryFromMongoDB(Filter filter)
        {
            if (!string.IsNullOrEmpty(filter.Search))
            {
                return false;
            }

            if (filter.DateMode != null)
                return true;

            return false;
        }
    }
}


