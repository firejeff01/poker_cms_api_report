using System;
using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.CupPlayerProfit;
using Poker.CMS.Report.Domain.Models;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.ReportFactory.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using CupPlayerProfitEntity = Poker.CMS.Report.Infrastructure.Entities.MongoDB.CupPlayerProfit;

namespace Poker.CMS.Report.Domain.Services.ReportFactory
{
    /// <summary>
    /// 個人盈虧 Service
    /// </summary>
    public class CupPlayerProfitService :
        IReportFactory<CupPlayerProfitEntity, Filter, SummaryData>,
        IFilterDefinitionFactory<CupPlayerProfitEntity, Filter>
    {
        private readonly IMongoDbRepository _mongoRepo;
        private readonly User _user;

        public CupPlayerProfitService(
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
            return new SummaryData();
        }

        /// <summary>
        /// 依據查詢條件取得 MongoDB 過濾條件
        /// </summary>
        public FilterDefinition<CupPlayerProfitEntity> GetFilterDefinition(Filter filter)
        {
            var filterBuilder = Builders<CupPlayerProfitEntity>.Filter;

            var filters = filterBuilder.Gte(x => x.EndTime, filter.StartDateTime) &
                          filterBuilder.Lte(x => x.EndTime, filter.EndDateTime);

            if (!string.IsNullOrEmpty(filter.Account))
            {
                filters &= filterBuilder.Eq(x => x.Account, filter.Account);
            }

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
                var playerAccount = filterBuilder.Regex(x => x.Account, regex);
                var playerNickname = filterBuilder.Regex(x => x.Nickname, regex);
                filters &= filterBuilder.Or(nameFilter, agentNameFilter, playerAccount, playerNickname);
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


