using AutoMapper;
using Microsoft.Extensions.Localization;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request.CupPlayerProfit;
using Poker.CMS.Report.Api.Models.Api.Response.CupPlayerProfit;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Poker.CMS.Report.Domain.Services.ReportFactory.Interface;
using ApiResponse = Poker.CMS.Report.Api.Models.Api.Response.CupPlayerProfit;
using DbModel = Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Filter = Poker.CMS.Report.Domain.DTOs.CupPlayerProfit.Filter;
using SummaryData = Poker.CMS.Report.Domain.DTOs.CupPlayerProfit.SummaryData;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    /// <summary>
    /// 個人盈虧 AppService（無 Excel/PDF 功能）
    /// </summary>
    public class CupPlayerProfitAppService : ICupPlayerProfitAppService
    {
        private readonly IStringLocalizer<CupPlayerProfitAppService> _localizer;
        private readonly IMapper _mapper;
        private readonly IReportListService<DbModel.CupPlayerProfit, Filter> _reportListService;
        private readonly IFilterFactory<Filter, ApiResponse.CupPlayerProfitListModel> _filterFactory;
        private readonly IReportFactory<DbModel.CupPlayerProfit, Filter, SummaryData> _reportFactory;

        public CupPlayerProfitAppService(
            IStringLocalizer<CupPlayerProfitAppService> localizer,
            IMapper mapper,
            IReportListService<DbModel.CupPlayerProfit, Filter> reportListService,
            IFilterFactory<Filter, ApiResponse.CupPlayerProfitListModel> filterFactory,
            IReportFactory<DbModel.CupPlayerProfit, Filter, SummaryData> reportFactory)
        {
            _localizer = localizer;
            _mapper = mapper;
            _reportListService = reportListService;
            _filterFactory = filterFactory;
            _reportFactory = reportFactory;
        }

        public async Task<CupPlayerProfitResponse> GetListAsync(QueryCupPlayerProfit query)
        {
            var filter = await _filterFactory.CreateAsync(query);
            var (list, totalCount) = await _reportListService.GetListAsync(filter);

            // 聚合 Summary（直接使用 ReportFactory 實作）
            var summary = await _reportFactory.GetAggregatedSummaryAsync(filter);

            var apiList = list.Select(r => new ApiResponse.CupPlayerProfitListModel
            {
                CupRuleId = r.CupRuleId,
                AgentId = r.AgentId,
                AgentName = r.AgentName,
                Uid = r.Uid,
                Account = r.Account,
                Nickname = r.Nickname,
                Name = r.Name,
                StartTime = Formatter.GetLocalDateTime(r.StartTime),
                EndTime = Formatter.GetLocalDateTime(r.EndTime),
                Type = (int)r.Type,
                TypeName = r.MinBonus > 0 ? r.Type != Common.Enums.CupType.Guaranteed ? _localizer[$@"cup_type_{r.Type.ToString().ToLower()}"] + "," + _localizer[$@"cup_type_guaranteed"] : _localizer[$@"cup_type_{r.Type.ToString().ToLower()}"] : _localizer[$@"cup_type_{r.Type.ToString().ToLower()}"],
                ServerId = (int)r.ServerId,
                ServerIdName = r.ServerId.ToString(),
                MaxSeat = r.MaxSeat,
                RegisterGold = Formatter.GetAmount(r.RegisterGold),
                Ticket = r.Ticket,
                BuyTime = r.BuyTime,
                TicketNum = r.TicketNum,
                BuyGold = Formatter.GetAmount(r.BuyGold),
                AllRound = r.AllRound,
                BonusGold = Formatter.GetAmount(r.BonusGold),
                ProfitGold = Formatter.GetAmount(r.PlayerProfit)
            }).ToList();

            var data = new ApiResponse.CupPlayerProfitModel
            {
                CupList = apiList
            };

            return new CupPlayerProfitResponse
            {
                RecordTotal = (int)totalCount,
                Data = data,
                Msg = totalCount == 0 ? _localizer["No Data"] : string.Empty
            };
        }

        public async Task<CupApiPlayerProfitResponse> GetApiListAsync(QueryApiCupPlayerProfit query)
        {
            var filter = await _filterFactory.CreateAsync(query);
            filter.SortDTO.Start = query.Start == 0 ? 0 : query.Start;
            filter.SortDTO.Length = query.Length == 0 ? 999999 : query.Length;
            var (list, totalCount) = await _reportListService.GetListAsync(filter);

            // 聚合 Summary（直接使用 ReportFactory 實作）
            var summary = await _reportFactory.GetAggregatedSummaryAsync(filter);

            var apiList = list.Select(r => new ApiResponse.CupApiPlayerProfitListModel
            {
                CupRuleId = r.CupRuleId,
                AgentName = r.AgentName,
                Uid = r.Uid,
                Account = r.Account,
                Nickname = r.Nickname,
                Name = r.Name,
                StartTime = new DateTimeOffset(r.StartTime).ToUnixTimeSeconds(),
                EndTime = new DateTimeOffset(r.EndTime).ToUnixTimeSeconds(),
                Type = (int)r.Type,
                TypeName = r.MinBonus > 0 ? r.Type != Common.Enums.CupType.Guaranteed ? _localizer[$@"cup_type_{r.Type.ToString().ToLower()}"] + "," + _localizer[$@"cup_type_guaranteed"] : _localizer[$@"cup_type_{r.Type.ToString().ToLower()}"] : _localizer[$@"cup_type_{r.Type.ToString().ToLower()}"],
                ServerId = (int)r.ServerId,
                ServerIdName = r.ServerId.ToString(),
                MaxSeat = r.MaxSeat,
                RegisterGold = r.RegisterGold,
                Ticket = r.Ticket,
                BuyTime = r.BuyTime,
                TicketNum = r.TicketNum,
                BuyGold = r.BuyGold,
                AllRound = r.AllRound,
                BonusGold = r.BonusGold,
                ProfitGold = r.PlayerProfit
            }).ToList();


            return new CupApiPlayerProfitResponse
            {
                RecordTotal = (int)totalCount,
                Data = apiList,
                Msg = totalCount == 0 ? _localizer["No Data"] : string.Empty
            };
        }
    }
}


