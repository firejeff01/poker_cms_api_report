using AutoMapper;
using Microsoft.Extensions.Localization;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request.CupAgentProfit;
using Poker.CMS.Report.Api.Models.Api.Response.CupAgentProfit;
using Poker.CMS.Report.Api.Models.Api.Response.CupAgentProfit;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Poker.CMS.Report.Domain.Services.ReportFactory.Interface;
using ApiResponse = Poker.CMS.Report.Api.Models.Api.Response.CupAgentProfit;
using DbModel = Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Filter = Poker.CMS.Report.Domain.DTOs.CupAgentProfit.Filter;
using SummaryData = Poker.CMS.Report.Domain.DTOs.CupAgentProfit.SummaryData;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    /// <summary>
    /// 賽事盈虧 AppService（無 Excel/PDF 功能）
    /// </summary>
    public class CupAgentProfitAppService : ICupAgentProfitAppService
    {
        private readonly IStringLocalizer<CupAgentProfitAppService> _localizer;
        private readonly IMapper _mapper;
        private readonly IReportListService<DbModel.CupAgentProfit, Filter> _reportListService;
        private readonly IFilterFactory<Filter, ApiResponse.CupAgentProfitListModel> _filterFactory;
        private readonly IReportFactory<DbModel.CupAgentProfit, Filter, SummaryData> _reportFactory;

        public CupAgentProfitAppService(
            IStringLocalizer<CupAgentProfitAppService> localizer,
            IMapper mapper,
            IReportListService<DbModel.CupAgentProfit, Filter> reportListService,
            IFilterFactory<Filter, ApiResponse.CupAgentProfitListModel> filterFactory,
            IReportFactory<DbModel.CupAgentProfit, Filter, SummaryData> reportFactory)
        {
            _localizer = localizer;
            _mapper = mapper;
            _reportListService = reportListService;
            _filterFactory = filterFactory;
            _reportFactory = reportFactory;
        }

        public async Task<CupAgentProfitResponse> GetListAsync(QueryCupAgentProfit query)
        {
            var filter = await _filterFactory.CreateAsync(query);
            var (list, totalCount) = await _reportListService.GetListAsync(filter);

            // 聚合 Summary（直接使用 ReportFactory 實作）
            var summary = await _reportFactory.GetAggregatedSummaryAsync(filter);

            var apiList = list.Select(r => new ApiResponse.CupAgentProfitListModel
            {
                Id = r.Id.ToString(),
                CupRuleId = r.CupRuleId,
                AgentId = r.AgentId,
                AgentIdName = r.AgentName,
                StartTime = Formatter.GetLocalDateTime(r.StartTime),
                EndTime = Formatter.GetLocalDateTime(r.EndTime),
                Status = _localizer[$@"cup_status_{r.Status.ToString().ToLower()}"],
                Name = r.Name,
                Type = (int)r.Type,
                TypeName = r.MinBonus > 0 ? r.Type != Common.Enums.CupType.Guaranteed ? _localizer[$@"cup_type_{r.Type.ToString().ToLower()}"] + "," + _localizer[$@"cup_type_guaranteed"] : _localizer[$@"cup_type_{r.Type.ToString().ToLower()}"] : _localizer[$@"cup_type_{r.Type.ToString().ToLower()}"],
                ServerId = (int)r.ServerId,
                ServerName = r.ServerId.ToString(),
                MaxSeat = r.MaxSeat,
                UnbrokenFlag = r.UnbrokenFl,
                Unbroken = r.UnbrokenFl ? _localizer["cup_status_broken"] : _localizer["cup_status_unbroken"],
                RegisterGold = Formatter.GetAmount(r.RegisterGold),
                JoinPpl = r.JoinPpl,
                AllPlayer = r.AllPlayer,
                BuyInPpl = r.BuyInPpl,
                TotalBuyInPpl = r.TotalBuyInPpl,
                RebuyInPpl = r.RebuyInPpl,
                Contribution = Formatter.GetPercentage(r.Contribution),
                TotalGold = Formatter.GetAmount(r.TotalGold),
                TotalBonus = Formatter.GetAmount(r.TotalBonus),
                TotalActualBonus = Formatter.GetAmount(r.TotalActualBonus),
                MinBonus = Formatter.GetAmount(r.MinBonus),
                PrizePoolRake = Formatter.GetPercentage(r.PrizePoolRake),
                Rake = Formatter.GetPercentage(r.Rake),
                RakeRake = Formatter.GetPercentage(r.RakeRake),
                RakeRakeAmount = Formatter.GetAmount(r.RakeRakeAmount),
                BonusRake = Formatter.GetPercentage(r.BonusRake),
                BonusAmount = Formatter.GetAmount(r.BonusAmount),
                ServiceAmount = Formatter.GetAmount(r.ServiceAmount),
                DistributableBonus = Formatter.GetAmount(r.DistributableBonus),
                AllocationTotalPurchaseAmount = Formatter.GetAmount(r.AllocationTotalPurchaseAmount),
                GaGoldSplit = Formatter.GetPercentage(r.GaGoldSplit),
                GoldSplit = Formatter.GetPercentage(r.GoldSplit),
                GameGoldSplit = Formatter.GetPercentage(r.GameGoldSplit),
                GameDevIncome = Formatter.GetAmount(r.GameDevIncome),
                GaIncome = Formatter.GetAmount(r.GaIncome),
                AgentIncome = Formatter.GetAmount(r.AgentIncome),
                AgentPayout = Formatter.GetAmount(r.AgentPayout),
                AgentActualBonus = Formatter.GetAmount(r.AgentActualBonus),
                TotalGameDevIncome = Formatter.GetAmount(r.TotalGameDevIncome)
            }).ToList();

            var data = new ApiResponse.CupAgentProfitModel
            {
                TotalPlayer = summary.TotalPlayer,
                TotalBuyIn = summary.TotalBuyIn,
                TotalGold = Formatter.GetAmount(summary.TotalGold),
                TotalBonus = Formatter.GetAmount(summary.TotalBonus),
                TotalMinBonus = Formatter.GetAmount(summary.TotalMinBonus),
                TotalAgentIncome = Formatter.GetAmount(summary.TotalAgentIncome),
                TotalAgentPayout = Formatter.GetAmount(summary.TotalAgentPayout),
                TotalAgentActualIncome = Formatter.GetAmount(summary.TotalAgentActualIncome),
                TotalGameDevIncome = Formatter.GetAmount(summary.TotalGameDevIncome),
                CupList = apiList
            };

            return new CupAgentProfitResponse
            {
                RecordTotal = (int)totalCount,
                Data = data,
                Msg = totalCount == 0 ? _localizer["No Data"] : string.Empty
            };
        }

        public async Task<CupApiAgentProfitResponse> GetApiListAsync(QueryApiCupAgentProfit query)
        {
            var filter = await _filterFactory.CreateAsync(query);
            var (list, totalCount) = await _reportListService.GetListAsync(filter);

            var apiList = list.Select(r => new ApiResponse.CupApiAgentProfitListModel
            {
                CupRuleId = r.CupRuleId,
                AgentIdName = r.AgentName,
                StartTime = new DateTimeOffset(r.StartTime).ToUnixTimeSeconds(),
                EndTime = new DateTimeOffset(r.EndTime).ToUnixTimeSeconds(),
                Status = _localizer[$@"cup_status_{r.Status.ToString().ToLower()}"],
                Name = r.Name,
                Type = (int)r.Type,
                TypeName = r.MinBonus > 0 ? r.Type != Common.Enums.CupType.Guaranteed ? _localizer[$@"cup_type_{r.Type.ToString().ToLower()}"] + "," + _localizer[$@"cup_type_guaranteed"] : _localizer[$@"cup_type_{r.Type.ToString().ToLower()}"] : _localizer[$@"cup_type_{r.Type.ToString().ToLower()}"],
                ServerId = (int)r.ServerId,
                ServerName = r.ServerId.ToString(),
                MaxSeat = r.MaxSeat,
                UnbrokenFl = r.UnbrokenFl,
                RegisterGold = r.RegisterGold,
                JoinPpl = r.JoinPpl,
                AllPlayer = r.AllPlayer,
                BuyInPpl = r.BuyInPpl,
                TotalBuyInPpl = r.TotalBuyInPpl,
                RebuyInPpl = r.RebuyInPpl,
                Contribution = r.Contribution,
                TotalGold = r.TotalGold,
                TotalBonus = r.TotalBonus,
                TotalActualBonus = r.TotalActualBonus,
                MinBonus = r.MinBonus,
                PrizePoolRake = (int)r.PrizePoolRake,
                Rake = (int)r.Rake,
                RakeRake = (int)r.RakeRake,
                RakeRakeAmount = r.RakeRakeAmount,
                BonusRake = (int)r.BonusRake,
                BonusAmount = r.BonusAmount,
                ServiceAmount = r.ServiceAmount,
                GameGoldSplit = (int)r.GameGoldSplit,
                GameDevIncome = r.GameDevIncome,
                DistributableBonus = r.DistributableBonus,
                AllocationTotalPurchaseAmount = r.AllocationTotalPurchaseAmount,
                MasterSplitRake = (int)r.GaGoldSplit,
                MasterAgentIncome = r.GaIncome,
                GoldSplit = (int)r.GoldSplit,
                AgentIncome = r.AgentIncome,
                AgentPayout = r.AgentPayout,
                AgentActualBonus = r.AgentActualBonus,
                TotalGameDevIncome = r.TotalGameDevIncome
            }).ToList();

            return new CupApiAgentProfitResponse
            {
                RecordTotal = (int)totalCount,
                CupList = apiList,
                Msg = totalCount == 0 ? _localizer["No Data"] : string.Empty
            };
        }
    }
}


