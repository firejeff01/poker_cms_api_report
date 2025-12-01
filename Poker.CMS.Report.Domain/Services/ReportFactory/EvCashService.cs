using MongoDB.Driver;
using Poker.CMS.Report.Domain.Services.ReportFactory.Interface;
using MongoDBEntity = Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Filter = Poker.CMS.Report.Domain.DTOs.EvCash.Filter;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Models;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Common.Extensions;

namespace Poker.CMS.Report.Domain.Services.ReportFactory
{
    public class EvCashService : IFilterDefinitionFactory<MongoDBEntity.EvEarning, Filter>
    {
        private readonly User _user;
        public EvCashService(ICurrentUserService userService)
        {
            _user = userService.User;

        }

        /// <summary>
        /// 依據查詢條件取得 MongoDB 過濾條件
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public FilterDefinition<EvEarning> GetFilterDefinition(Filter filter)
        {
            var f = Builders<EvEarning>.Filter;

            var filters = f.Gte(x => x.CreateTime, filter.StartDateTime)
                         & f.Lte(x => x.CreateTime, filter.EndDateTime);

            // 角色資料範圍限制
            if (_user.Role == Role.Agent)
                filters &= f.Eq(x => x.AgentId, _user.AgentId);
            else if (_user.Role == Role.GA)
                filters &= f.Eq(x => x.GaId, _user.GaId);


            if (!string.IsNullOrWhiteSpace(filter.IncomeType))
            {
                var incomeTypeMap = new Dictionary<string, IncomeType>
                {
                    { IncomeType.EvCompensation.GetTextKey(), IncomeType.EvCompensation },
                    { IncomeType.EvIncome.GetTextKey(), IncomeType.EvIncome }
                };

                if (incomeTypeMap.TryGetValue(filter.IncomeType, out var incomeType))
                {
                    filters &= f.Eq(x => x.IncomeType, incomeType);
                }
                else
                {
                    filters &= f.Eq(x => x.IncomeType, (IncomeType)(-1));
                }
            }

            // 搜尋條件
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var roleFilters = new List<FilterDefinition<EvEarning>>
                {
                    f.Eq(x => x.Account, filter.Search),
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
