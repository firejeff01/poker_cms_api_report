using Microsoft.Extensions.Localization;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request.PlayerTradeLog;
using Poker.CMS.Report.Api.Models.Api.Response.PlayerTradeLog;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;

using ApiResponse = Poker.CMS.Report.Api.Models.Api.Response.PlayerTradeLog;

using DbModel = Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Filter = Poker.CMS.Report.Domain.DTOs.PlayerTradeLog.Filter;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    public class PlayerTradeLogAppService : IPlayerTradeLogAppService
    {
        private readonly IReportListService<DbModel.GoldLog, Filter> _reportService;

        private readonly IStringLocalizer _localizer;
        private readonly IFilterFactory<Filter, ApiResponse.PlayerTradeLog> _filterFactory;

        private readonly IPlayerTradeLogService _playerTradeLogService;

        public PlayerTradeLogAppService(
            IStringLocalizer localizer,
            IFilterFactory<Filter, ApiResponse.PlayerTradeLog> filterFactory,
            IReportListService<DbModel.GoldLog, Filter> reportService,
            IPlayerTradeLogService playerTradeLogService)
        {
            _localizer = localizer;
            _filterFactory = filterFactory;
            _reportService = reportService;
            _playerTradeLogService = playerTradeLogService;
        }

        public async Task<PlayerTradeLogResponse> GetListAsync(QueryPlayerTradeLog query)
        {
            var filter = await _filterFactory.CreateAsync(query);
            var response = await GenerateListAsync(filter);
            return response;
        }

        private async Task<ApiResponse.PlayerTradeLogResponse> GenerateListAsync(Filter filter)
        {
            (IEnumerable<DbModel.GoldLog> list, long totalCount) = await _reportService.GetListAsync(filter);

            return new PlayerTradeLogResponse
            {
                RecordsTotal = (int)totalCount,
                Data = ConvertToApiData(list),
                Msg = totalCount == 0 ? _localizer["No Data"] : string.Empty,
            };
        }

        private IEnumerable<ApiResponse.PlayerTradeLog> ConvertToApiData(IEnumerable<DbModel.GoldLog> list)
        {
            return list.Select(r => new ApiResponse.PlayerTradeLog
            {
                Id = r.Id.ToString(),
                Account = r.Account,
                ClientUid = r.ClientUid.ToString(),
                PlayerNickname = r.PlayerNickname,
                AgentName = r.AgentName,
                CompanyName = r.CompanyName,
                CauseText = r.Cause.GetText(),
                CauseCategory = GoldCauseHelper.GetCategory(r.Cause).GetLocalizedDescription(),
                GoldCause = r.Cause,
                GoldOld = Formatter.GetAmount(r.GoldOld),
                GoldAdd = Formatter.GetAmount(r.GoldAdd),
                GoldNew = Formatter.GetAmount(r.GoldNew),
                GoldType = r.GoldType,
                GoldTypeName = r.GoldType.GetText(),
                CreateTime = Formatter.GetLocalDateTime(r.CreateTime),
                Status = r.ErrorCode == 1? true: false,
                StatusName = r.ErrorCode == 1 ? _localizer["success"] : _localizer["failed"],

            });
        }

        /// <summary>
		/// 取得金流異動原因選項清單
		/// </summary>
		public IEnumerable<ApiResponse.PlayerTradeLogCause> GetCauseSelect()
        {
            var list = _playerTradeLogService.GetTradeGoldCauseList();
            return list
                .Select(cause => new ApiResponse.PlayerTradeLogCause
                {
                    Cause = cause,
                    CauseText = cause.GetText()
                });
        }
    }
}