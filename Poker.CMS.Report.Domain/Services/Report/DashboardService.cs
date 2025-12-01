using AutoMapper;
using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Report.Domain.Models;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Filter = Poker.CMS.Report.Domain.DTOs.DashboardLog.Filter;

namespace Poker.CMS.Report.Domain.Services.Report
{
    public class DashboardService : IDashboardService
    {
        private readonly IMongoDbRepository _mongoDb;
        private readonly User _user;
        private readonly IMapper _mapper;

        public DashboardService(
            IMongoDbRepository mongoDb,
            ICurrentUserService userService,
            IMapper mapper
            )
        {
            _mongoDb = mongoDb;
            _user = userService.User;
            _mapper = mapper;
        }

        /// <summary>
        /// 根據查詢條件取得單筆DashboardLog資料
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public async Task<DashboardLog> GetListAsync(Filter filter)
        {
            var collection = _mongoDb.GetCollection<DashboardLog>();
            var filterDefinition = await GetFilterDefinitionAsync<DashboardLog>(filter);
            var find = collection.Find(filterDefinition);
            return await find.FirstOrDefaultAsync() ?? new DashboardLog();
        }

        public async Task<GamesProportion> GetGamesProportion(Filter filter)
        {
            var collection = _mongoDb.GetCollection<GamesProportion>();
            var filterDefinition = await GetFilterDefinitionAsync<GamesProportion>(filter);
            var find = collection.Find(filterDefinition);
            return await find.FirstOrDefaultAsync() ?? new GamesProportion();
        }

        public async Task<string> GetMaximum(Filter filter, string item)
        {
            var collection = _mongoDb.GetCollection<DashboardLog>();

            var queryDateTime = filter.StartDateTime;
            filter.StartDateTime = queryDateTime.StartOfWeek();
            filter.EndDateTime = queryDateTime.EndOfWeek();

            var filterDefinition = await GetFilterDefinitionAsync<DashboardLog>(filter);

            var sortDefinition = item.ToLower() switch
            {
                "game" => Builders<DashboardLog>.Sort.Descending(x => x.PlayersInGame),
                "online" => Builders<DashboardLog>.Sort.Descending(x => x.OnlinePlayer),
                _ => throw new ArgumentException($"Invalid item: {item}", nameof(item))
            };

            var maxValue = await collection
                .Find(filterDefinition)
                .Sort(sortDefinition)
                .Limit(1)
                .Project(x => item.ToLower() == "game" ? x.PlayersInGame : x.OnlinePlayer)
                .FirstOrDefaultAsync();

            return maxValue.ToString("N0");
        }

        /// <summary>
        /// 依據查詢條件取得 mongodb 的查詢條件
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        private async Task<FilterDefinition<T>> GetFilterDefinitionAsync<T>(Filter filter) where T : class
        {
            var filterBuilder = Builders<T>.Filter;

            var filters = new List<FilterDefinition<T>>
            {
                filterBuilder.Gte("StartDateTime", filter.StartDateTime),
                filterBuilder.Lte("EndDateTime", filter.EndDateTime)
            };

            if (_user.IsAuthenticated)
            {
                filters.Add(filterBuilder.Eq("GaId", _user.GaId));
                filters.Add(filterBuilder.Eq("AgentId", _user.AgentId));
            }
            else
            {
                if (filter.GaId != null)
                    filters.Add(filterBuilder.Eq("GaId", filter.GaId));

                if (filter.AgentId != null)
                    filters.Add(filterBuilder.Eq("AgentId", filter.AgentId));
            }

            return filterBuilder.And(filters);
        }

        /// <summary>
        /// 用目前的 Filter 取得上一個時間區間的 Filter
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public Filter GetPreviousFilter(Filter filter)
        {
            var previousFilter = _mapper.Map<Filter>(filter);

            (DateTime start, DateTime end) = filter.DateMode == QueryDateMode.Yesterday
                ? (filter.StartDateTime.AddDays(-1), filter.EndDateTime.AddDays(-1))
                : filter.DateMode.Value.GetPrevious().GetTimeDuration();

            previousFilter.StartDateTime = start;
            previousFilter.EndDateTime = end;
            return previousFilter;
        }

    }
}
