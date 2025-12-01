using MongoDB.Driver;
using Poker.CMS.Report.Domain.Services.ReportFactory.Interface;
using MongoDBEntity = Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Filter = Poker.CMS.Report.Domain.DTOs.Profit.Filter;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Models;

namespace Poker.CMS.Report.Domain.Services.ReportFactory
{
    public class ProfitService : IFilterDefinitionFactory<MongoDBEntity.AgentProfit, Filter>
    {
        private readonly User _user;
        public ProfitService(ICurrentUserService userService) { 
            _user = userService.User;

        }
        /// <summary>
        /// 依據查詢條件取得 MongoDB 過濾條件
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public FilterDefinition<AgentProfit> GetFilterDefinition(Filter filter)
        {
            var f = Builders<AgentProfit>.Filter;

            var filters = f.Gte(x => x.CreateTime, filter.StartDateTime)
                         & f.Lte(x => x.CreateTime, filter.EndDateTime);

            // 角色資料範圍限制
            if (_user.Role == Role.Agent)
                filters &= f.Eq(x => x.AgentId, _user.AgentId);
            else if (_user.Role == Role.GA)
                filters &= f.Eq(x => x.GaId, _user.GaId);

            if (!filter.IsGameReport)
                filters &= f.Eq(x => x.RecordType, RecordType.Original);

            // 搜尋條件
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var roleFilters = new List<FilterDefinition<AgentProfit>>
                {
                    f.Eq(x => x.RoundId, filter.Search),
                };

                if (_user.Role != Role.Agent)
                {
                    roleFilters.Add(f.Eq(x => x.AgentName, filter.Search));
                    roleFilters.Add(f.Eq(x => x.AgentCompanyName, filter.Search));
                }

                if (_user.Role != Role.GA && _user.Role != Role.Agent)
                {
                    roleFilters.Add(f.Eq(x => x.GaName, filter.Search));
                    roleFilters.Add(f.Eq(x => x.GaCompanyName, filter.Search));
                }

                filters &= f.Or(roleFilters);
            }

            return filters;
        }
    }
}
