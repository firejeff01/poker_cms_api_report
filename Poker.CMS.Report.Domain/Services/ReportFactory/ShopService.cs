
using Poker.CMS.Report.Domain.Services.ReportFactory.Interface;
using MongoDBEntity = Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Filter = Poker.CMS.Report.Domain.DTOs.Shop.Filter;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Models;
using MongoDB.Driver;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Domain.Services.ReportFactory
{
    public class ShopService : IFilterDefinitionFactory<MongoDBEntity.ShopEarning, Filter>
    {
        private readonly User _user;
        public ShopService(ICurrentUserService userService)
        {
            _user = userService.User;

        }

        public FilterDefinition<ShopEarning> GetFilterDefinition(Filter filter)
        {
            var f = Builders<ShopEarning>.Filter;

            var filters = f.Gte(x => x.CreateTime, filter.StartDateTime)
                         & f.Lte(x => x.CreateTime, filter.EndDateTime);

            // 角色資料範圍限制
            if (_user.Role == Role.Agent)
                filters &= f.Eq(x => x.AgentId, _user.AgentId);
            else if (_user.Role == Role.GA)
                filters &= f.Eq(x => x.GaId, _user.GaId);

            // 搜尋條件
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var roleFilters = new List<FilterDefinition<ShopEarning>>
                {
                    f.Eq(x => x.OrderId, filter.Search),
                    f.Eq(x => x.Account, filter.Search),
                    f.Eq(x => x.Nickname, filter.Search),
                    f.Eq(x => x.ProductId, filter.Search),
                    f.Eq(x => x.ProductName, filter.Search)
                };

                if (_user.Role != Role.Agent )
                {
                    roleFilters.Add(f.Eq(x => x.AgentName, filter.Search));
                }

                filters &= f.Or(roleFilters);
            }

            return filters;
        }
    }
}
