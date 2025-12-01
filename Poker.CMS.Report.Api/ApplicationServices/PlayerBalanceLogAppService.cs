using AutoMapper;
using Microsoft.Extensions.Localization;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request.PlayerBalanceLog;
using Poker.CMS.Report.Api.Models.Api.Response.PlayerBalanceLog;
using Poker.CMS.Report.Domain.Helpers.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using ApiResponse = Poker.CMS.Report.Api.Models.Api.Response.PlayerBalanceLog;
using Filter = Poker.CMS.Report.Domain.DTOs.PlayerBalanceLog.Filter;
using GoldCause = Poker.CMS.Common.Enums.GoldCause;
using GoldType = Poker.CMS.Common.Enums.GoldType;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    /// <summary>
    /// 玩家錢包餘額異動記錄
    /// </summary>
    public class PlayerBalanceLogAppService : IPlayerBalanceLogAppService
    {
        private readonly IMongoDbRepository _mongoRepo;
        private readonly IMapper _mapper;
        private readonly IMongoQueryHelper<GoldLog> _sortService;
        private readonly IStringLocalizer _localizer;

        public PlayerBalanceLogAppService(
            IMongoDbRepository mongoRepo,
            IMapper mapper,
            IStringLocalizer localizer,
            IMongoQueryHelper<GoldLog> sortService)
        {
            _mongoRepo = mongoRepo;
            _mapper = mapper;
            _localizer = localizer;
            _sortService = sortService;
        }

        /// <summary>
        /// 取得玩家錢包餘額異動記錄清單 V2
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<PlayerBalanceLogResponse> GetList(QueryPlayerBalanceLog query)
        {
            var filter = _mapper.Map<Filter>(query);
            var response = await GenerateListAsync(filter);
            return response;
        }

        private async Task<ApiResponse.PlayerBalanceLogResponse> GenerateListAsync(Filter filter)
        {
            var collection = _mongoRepo.GetCollection<GoldLog>();
            var filterDefinition = await GetFilterDefinitionAsync(filter);
            // 查詢
            var find = collection.Find(filterDefinition);

            // 計算總筆數
            var totalCount = await find.CountDocumentsAsync();

            // 執行排序和分頁
            var sortedAndPagedQuery = _sortService.Page(_sortService.Sort(find, filter.SortDTO), filter.SortDTO);

            var projected = sortedAndPagedQuery.Project<GoldLog>(Builders<GoldLog>.Projection.Expression(x => x));

            var response = new ApiResponse.PlayerBalanceLogResponse
            {
                RecordsTotal = (int)totalCount,
                Data = ConvertToApiModel(await projected.ToListAsync()),
                Msg = totalCount == 0 ? _localizer["No Data"] : string.Empty
            };

            return response;
        }

        private IEnumerable<ApiResponse.PlayerBalanceLog> ConvertToApiModel(IEnumerable<GoldLog> list)
        {
            var result = list.Select(r => new ApiResponse.PlayerBalanceLog
            {
                Id = r.Id.ToString(),
                AgentName = r.AgentName,
                CompanyName = r.CompanyName,
                ClientUid = r.ClientUid.ToString(),
                Account = r.Account,
                Cause = (GoldCause)r.Cause,
                CauseName = ((GoldCause)r.Cause).GetText(),
                GoldOld = Formatter.GetAmountValue(r.GoldOld),
                GoldAdd = Formatter.GetAmountValue(r.GoldAdd),
                GoldNew = Formatter.GetAmountValue(r.GoldNew),
                CreateTime = Formatter.GetLocalDateTime(r.CreateTime),
                GoldType = r.GoldType,
                Currency = r.GoldType.GetText(),
                StatusName = r.ErrorCode == 1 ? _localizer["success"] : _localizer["failed"],
                Status = r.ErrorCode == 1 ? true : false,
            });

            return result;
        }

        /// <summary>
        /// 依據查詢條件取得 MongoDB 過濾條件
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public async Task<FilterDefinition<GoldLog>> GetFilterDefinitionAsync(Filter filter)
        {
            var filterBuilder = Builders<GoldLog>.Filter;
            var goldTypes = new List<GoldType> { GoldType.Coin, GoldType.Diamond, GoldType.DeadChips };

            var filters = filterBuilder.Gte(x => x.CreateTime, filter.StartDateTime) &
                          filterBuilder.Lte(x => x.CreateTime, filter.EndDateTime) &
                          filterBuilder.Eq(x => x.ClientUid, filter.ClientUid) &
                          filterBuilder.In(x => x.GoldType, goldTypes);

            if (filter.GoldCause.HasValue)
            {
                filters &= filterBuilder.Eq(x => x.Cause, filter.GoldCause);
            }

            if (filter.GoldType.HasValue)
            {
                filters &= filterBuilder.Eq(x => x.GoldType, filter.GoldType);
            }

            return filters;
        }
    }
}