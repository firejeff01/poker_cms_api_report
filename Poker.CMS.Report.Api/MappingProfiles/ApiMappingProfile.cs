using AutoMapper;
using Poker.CMS.Api.Models.Api.Request.EVCashoutLog;
using Poker.CMS.Report.Api.Models.Api.Request;
using Poker.CMS.Report.Api.Models.Api.Request.AgentProfit;
using Poker.CMS.Report.Api.Models.Api.Request.BetLog;
using Poker.CMS.Report.Api.Models.Api.Request.Dashboard;
using Poker.CMS.Report.Api.Models.Api.Request.DepositLog;
using Poker.CMS.Report.Api.Models.Api.Request.EVCashoutLog;
using Poker.CMS.Report.Api.Models.Api.Request.HostProfitLog;
using Poker.CMS.Report.Api.Models.Api.Request.PlayerBalanceLog;
using Poker.CMS.Report.Api.Models.Api.Request.PlayerGameLog;
using Poker.CMS.Report.Api.Models.Api.Request.PlayerProfitRanking;
using Poker.CMS.Report.Api.Models.Api.Request.PlayerTradeLog;
using Poker.CMS.Report.Api.Models.Api.Request.PlayerTransfer;
using Poker.CMS.Report.Api.Models.Api.Request.ProfitLog;
using Poker.CMS.Report.Api.Models.Api.Request.RoundSeatLog;
using Poker.CMS.Report.Api.Models.Api.Request.StoreTradeLog;
using Poker.CMS.Report.Api.Models.Api.Request.TableProfitLog;
using Poker.CMS.Report.Api.Models.Api.Request.CupAgentProfit;
using Poker.CMS.Report.Api.Models.Api.Request.CupPlayerProfit;
using Poker.CMS.Report.Api.Models.Api.Response.AgentProfit;
using Poker.CMS.Report.Api.Models.Api.Response.DepositLog;
using Poker.CMS.Report.Api.Models.Api.Response.GAProfit;
using Poker.CMS.Report.Domain.DTOs;
using Poker.CMS.Report.Domain.DTOs.Interface;
using Poker.CMS.Report.Domain.DTOs.PlayerTransfer;
using ApiResponse = Poker.CMS.Report.Api.Models.Api.Response;
using DepositLog = Poker.CMS.Report.Domain.DTOs.DepositLog;
using Poker.CMS.Common.Helpers;

using DTO = Poker.CMS.Report.Domain.DTOs;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.Helpers;
using Microsoft.Extensions.Localization;
using Poker.CMS.Report.Api.ApplicationServices;
using Poker.CMS.Report.Api.Models.Api.Request.AgentManagement;
using Poker.CMS.Report.Api.Models.Api.Request.GaManagement;
using Poker.CMS.Report.Api.Models.Api.Request.GameManagement;
using Poker.CMS.Common.Extensions;

namespace Poker.CMS.Report.Api.MappingProfiles
{
    /// <summary>
    /// Mapping profile for API
    /// </summary>
    /// <seealso cref="Profile" />
    public class ApiMappingProfile : Profile
    {
        /// <summary>Initializes a new instance of the <see cref="ApiMappingProfile" /> class.</summary>
        public ApiMappingProfile(IStringLocalizer<ApiMappingProfile> localizer)
        {
            // 排序分頁
            CreateMap<ISortable, SortDTO>()
            .ForMember(dest => dest.SortDir, opt => opt.MapFrom(src => src.SortDir))
            .ForMember(dest => dest.Sort, opt => opt.MapFrom(src => src.Sort))
            .ForMember(dest => dest.Start, opt => opt.MapFrom(src => src.Start))
            .ForMember(dest => dest.Length, opt => opt.MapFrom(src => src.Length));

            // 報表的查詢基本條件
            CreateMap<IReportQueryBase, IReportFilter>()
            .ForMember(dest => dest.StartDateTime,
                        opt => opt.MapFrom(src => DateTime.Parse(src.StartDateTime)))
            .ForMember(dest => dest.EndDateTime,
                        opt => opt.MapFrom(src => DateTime.Parse(src.EndDateTime)))
            .ForMember(dest => dest.DateMode,
                        opt => opt.MapFrom(scr => MappingHelpers.GetQueryDateMode(scr.DateMode)))
            .ForMember(dest => dest.SortDTO, opt => opt.MapFrom(src => src))
            .IncludeAllDerived();

            // 只有時間查詢條件 沒有 DateMode 時用這個
            CreateMap<IDatetimeQuery, IDateTimeFilter>()
            .ForMember(dest => dest.StartDateTime, opt =>
            {
                opt.PreCondition(src => !string.IsNullOrEmpty(src.StartDateTime));
                opt.MapFrom(src => DateTime.Parse(src.StartDateTime));
            }).ForMember(dest => dest.EndDateTime, opt =>
            {
                opt.PreCondition(src => !string.IsNullOrEmpty(src.EndDateTime));
                opt.MapFrom(src => DateTime.Parse(src.EndDateTime));
            }).IncludeAllDerived();

            // 代理商 API 的查詢基本條件
            CreateMap<IAgentQueryBase, IReportFilter>()
            .ForMember(dest => dest.StartDateTime,
                        opt => opt.MapFrom(src => DateTime.Parse(src.StartDateTime)))
            .ForMember(dest => dest.EndDateTime,
                        opt => opt.MapFrom(src => DateTime.Parse(src.EndDateTime)))
            .ForMember(dest => dest.SortDTO, opt => opt.MapFrom(src => src))
            .IncludeAllDerived();

            // Excel ID List
            CreateMap<IQueryExcel, IExcelFilter>()
                   .ForMember(dest => dest.ExcelIdList,
                              opt => opt.MapFrom(src => MappingHelpers.GetExcelIdList(src.ExcelId)))
                   .IncludeAllDerived();

            #region RoundSeatLog

            CreateMap<QueryRoundSeatLogForAgent, DTO.RoundSeatLog.Filter>()
                .ForMember(dest => dest.ClientUid,
                            opt => opt.MapFrom(src => MappingHelpers.GetClientUid(src.ClientUid)));

            CreateMap<QueryRoundSeatLog, DTO.RoundSeatLog.Filter>()
                .ForMember(dest => dest.ClientUid,
                            opt => opt.MapFrom(src => MappingHelpers.GetClientUid(src.ClientUid)));

            CreateMap<QueryRoundSeatLogExcel, DTO.RoundSeatLog.Filter>()
                .ForMember(dest => dest.ExcelIdList,
                            opt => opt.MapFrom(scr => MappingHelpers.GetExcelIdList(scr.ExcelId)));

            #endregion RoundSeatLog

            #region BetLog

            CreateMap<AgentQueryBase, DTO.RoundSeatLog.Filter>();

            CreateMap<QueryBetLog, DTO.RoundSeatLog.Filter>()
               .ForMember(dest => dest.BetId, opt =>
               {
                   opt.PreCondition(src => !string.IsNullOrEmpty(src.BetId));
                   opt.MapFrom(src => long.Parse(src.BetId));
               });

            CreateMap<QueryBetLogExcel, DTO.RoundSeatLog.Filter>()
                .IncludeBase<QueryBetLog, DTO.RoundSeatLog.Filter>();

            #endregion BetLog

            #region PlayerGameLog

            CreateMap<QueryPlayerGameLog, DTO.PlayerGameLog.Filter>();

            CreateMap<QueryPlayerGameLogExcel, DTO.PlayerGameLog.Filter>()
                .ForMember(dest => dest.ClientUidList,
                    opt => opt.MapFrom(scr => MappingHelpers.GetClientUidList(scr.ExcelId)));

            CreateMap<QueryPlayerGameLogPDF, DTO.PlayerGameLog.Filter>()
                .ForMember(dest => dest.StartDateTime,
                    opt => opt.MapFrom(src => DateTime.Parse(src.StartDateTime)))
                .ForMember(dest => dest.EndDateTime,
                    opt => opt.MapFrom(src => DateTime.Parse(src.EndDateTime)));

            #endregion PlayerGameLog

            #region DepositLog

            CreateMap<QueryDepositLog, DepositLog.Filter>();

            CreateMap<QueryDepositLogExcel, DepositLog.Filter>();

            CreateMap<ApiResponse.DepositLog.DepositLog, DepositLogPDFContent>();

            #endregion DepositLog

            #region AgentProfit

            CreateMap<QueryAgentProfit, DTO.AgentProfit.Filter>();
            CreateMap<QueryAgentProfitForAgent, DTO.AgentProfit.Filter>();
            CreateMap<QueryAgentProfitExcel, DTO.AgentProfit.Filter>();

            #endregion AgentProfit

            #region CupAgentProfit

            CreateMap<QueryCupAgentProfit, DTO.CupAgentProfit.Filter>();
            CreateMap<QueryApiCupAgentProfit, DTO.CupAgentProfit.Filter>();

            #endregion CupAgentProfit

            #region CupPlayerProfit
            CreateMap<QueryCupPlayerProfit, DTO.CupPlayerProfit.Filter>();
            CreateMap<QueryApiCupPlayerProfit, DTO.CupPlayerProfit.Filter>();
            #endregion CupPlayerProfit

            #region GAProfit

            CreateMap<GAProfit, AgentProfit>();
            CreateMap<GAProfitPDFContent, AgentProfitPDFContent>();

            #endregion GAProfit

            #region AgentTransfer / PlayerTransfer

            CreateMap<QueryPlayerTransfer, Filter>();

            CreateMap<QueryPlayerTransferExcel, Filter>()
                .ForMember(dest => dest.ExcelIdList,
                            opt => opt.MapFrom(scr => MappingHelpers.GetExcelIdList(scr.ExcelId)));

            #endregion AgentTransfer / PlayerTransfer

            #region ProfitLog

            CreateMap<AgentQueryBase, DTO.ProfitLog.Filter>();
            CreateMap<QueryProfitLog, DTO.ProfitLog.Filter>();
            CreateMap<QueryProfitLog, DTO.ProfitLog.Filter>();
            CreateMap<QueryProfitLogExcel, DTO.ProfitLog.Filter>();
            CreateMap<QueryProfitLogExcel, DTO.ProfitLog.Filter>();

            #endregion ProfitLog

            #region EVCashoutLog

            CreateMap<QueryEVCashoutLog, DTO.EVCashoutLog.Filter>();
            CreateMap<QueryEVCashoutLogForAgent, DTO.EVCashoutLog.Filter>();
            CreateMap<QueryEVCashoutLogExcel, DTO.EVCashoutLog.Filter>()
                .ForMember(dest => dest.ExcelIdList,
                            opt => opt.MapFrom(scr => MappingHelpers.GetExcelIdList(scr.ExcelId)));

            #endregion EVCashoutLog

            #region HostProfitLog

            CreateMap<QueryHostProfitLog, DTO.HostProfitLog.Filter>();
            CreateMap<QueryHostProfitLogForAgent, DTO.HostProfitLog.Filter>();

            #endregion HostProfitLog

            #region StoreTradeLog

            CreateMap<QueryStoreTradeLog, DTO.StoreTradeLog.Filter>();
            CreateMap<QueryStoreTradeLogForAgent, DTO.StoreTradeLog.Filter>();

            #endregion StoreTradeLog

            #region TableProfitLog

            CreateMap<QueryTableProfitLog, DTO.TableProfitLog.Filter>();

            #endregion TableProfitLog

            #region Dashboard

            CreateMap<QueryDashboard, DTO.DashboardLog.Filter>();

            #endregion Dashboard

            #region PlayerBalanceLog

            CreateMap<QueryPlayerBalanceLog, DTO.PlayerBalanceLog.Filter>()
            .ForMember(dest => dest.SortDTO, opt => opt.MapFrom(src => src));

            #endregion PlayerBalanceLog

            #region PlayerTradeLog

            CreateMap<QueryPlayerTradeLog, DTO.PlayerTradeLog.Filter>();

            #endregion PlayerTradeLog

            #region OperationLog

            CreateMap<Models.Api.Request.OperationLog.Query, DTO.OperationLog.Filter>();
            CreateMap<Common.OperationLog.OperationLog, Models.Api.Response.OperationLog.Record>();

            #endregion
            
            #region PlayerProfitRanking

            CreateMap<QueryPlayerProfitRanking, DTO.PlayerProfitRanking.Filter>()
                .ForMember(dest => dest.SortDTO, opt => opt.MapFrom(src => src));

            CreateMap<QueryPlayerProfitRankingExcel, DTO.PlayerProfitRanking.Filter>()
                .ForMember(dest => dest.SortDTO, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.ExcelIdList,
                            opt => opt.MapFrom(scr => MappingHelpers.GetExcelIdList(scr.ExcelId)));

            #endregion PlayerProfitRanking

            #region BaseReportResponse
            CreateMap<IQueryProfit, DTO.Profit.Filter>()
                .ForMember(dest => dest.Search, opt => opt.MapFrom(src => src.Search))
                .ForMember(dest => dest.IsGameReport, opt => opt.MapFrom(src => src.IsGameReport));

            CreateMap<QueryGaManagementProfit, DTO.Profit.Filter>()
                .ForMember(dest => dest.StartDateTime,
                    opt => opt.MapFrom(src => DateTime.Parse(src.StartDateTime)))
                .ForMember(dest => dest.EndDateTime,
                    opt => opt.MapFrom(src => DateTime.Parse(src.EndDateTime)))
                .ForMember(dest => dest.DateMode,
                            opt => opt.MapFrom(scr => MappingHelpers.GetQueryDateMode(scr.DateMode)))
                .ForMember(dest => dest.Search, opt => opt.MapFrom(src => src.Search))
                .ForMember(dest => dest.SortDTO, opt => opt.MapFrom(src => new SortDTO
                {
                    Sort = src.Sort,
                    SortDir = src.SortDir,
                    Start = src.Start,
                    Length = src.Length,
                }));

            CreateMap<QueryAgentManagementProfit, DTO.Profit.Filter>()
                .ForMember(dest => dest.StartDateTime,
                    opt => opt.MapFrom(src => DateTime.Parse(src.StartDateTime)))
                .ForMember(dest => dest.EndDateTime,
                    opt => opt.MapFrom(src => DateTime.Parse(src.EndDateTime)))
                .ForMember(dest => dest.DateMode,
                            opt => opt.MapFrom(scr => MappingHelpers.GetQueryDateMode(scr.DateMode)))
                .ForMember(dest => dest.Search, opt => opt.MapFrom(src => src.Search))
                .ForMember(dest => dest.SortDTO, opt => opt.MapFrom(src => new SortDTO
                {
                    Sort = src.Sort,
                    SortDir = src.SortDir,
                    Start = src.Start,
                    Length = src.Length,
                }));

            CreateMap<QueryGameManagementProfit, DTO.Profit.Filter>()
                .ForMember(dest => dest.StartDateTime,
                    opt => opt.MapFrom(src => DateTime.Parse(src.StartDateTime)))
                .ForMember(dest => dest.EndDateTime,
                    opt => opt.MapFrom(src => DateTime.Parse(src.EndDateTime)))
                .ForMember(dest => dest.DateMode,
                            opt => opt.MapFrom(scr => MappingHelpers.GetQueryDateMode(scr.DateMode)))
                .ForMember(dest => dest.Search, opt => opt.MapFrom(src => src.Search))
                .ForMember(dest => dest.SortDTO, opt => opt.MapFrom(src => new SortDTO
                {
                    Sort = src.Sort,
                    SortDir = src.SortDir,
                    Start = src.Start,
                    Length = src.Length,
                }));

            CreateMap<Poker.CMS.Report.Infrastructure.Entities.MongoDB.AgentProfit, Poker.CMS.Report.Api.Models.Api.Response.BaseProfitResponse>()
                .ForMember(d => d.Id, o => o.MapFrom(s => s.Id.ToString()))
                .ForMember(d => d.GaName, o => o.MapFrom(s => s.GaName))
                .ForMember(d => d.GaCompanyName, o => o.MapFrom(s => s.GaCompanyName))
                .ForMember(d => d.AgentName, o => o.MapFrom(s => s.AgentName))
                .ForMember(d => d.AgentCompanyName, o => o.MapFrom(s => s.AgentCompanyName))
                .ForMember(d => d.RoundId, o => o.MapFrom(s => s.RoundId))
                .ForMember(d => d.GoldType, o => o.MapFrom(s => (GoldType)s.GoldType))
                .ForMember(d => d.GoldTypeName, o => o.MapFrom(s => localizer["usd"]))
                .ForMember(d => d.RoundBelong, o => o.MapFrom(s =>
                    $"{(s.SeaType.HasValue ? EnumCacheHelper.SeaTypeText[(SeaType)s.SeaType] : string.Empty)}/" +
                    $"{EnumCacheHelper.ServerDesc[(ServerId)s.ServerId]}/" +
                    $"{(s.TableType.HasValue ? EnumCacheHelper.TableTypeText[(TableType)s.TableType] : string.Empty)}"
                ))
                .ForMember(d => d.SettlementStatus, o => o.MapFrom(_ => 1))
                .ForMember(d => d.SettlementStatusName, o => o.MapFrom(_ => localizer["settled"]))
                .ForMember(d => d.CreateTime, o => o.MapFrom(s => Formatter.GetLocalDateTime(s.CreateTime)))
                .ForMember(d => d.AgentContributionSplit, o => o.MapFrom(s => Formatter.GetPercentage(s.AgentContributionSplit)))
                .ForMember(d => d.Rake, o => o.MapFrom(s => Formatter.GetPercentage(s.Rake)));
            #endregion

            #region GaManagementProfit
            CreateMap<Poker.CMS.Report.Infrastructure.Entities.MongoDB.AgentProfit, Poker.CMS.Report.Api.Models.Api.Response.GaManagement.GaManagementProfit>()
                .IncludeBase<Poker.CMS.Report.Infrastructure.Entities.MongoDB.AgentProfit, Poker.CMS.Report.Api.Models.Api.Response.BaseProfitResponse>() // Base 欄位
                .ForMember(d => d.AllRakeGold, o => o.MapFrom(s => Formatter.GetAmount(s.RakeGoldExcludingHostShare))) // 總代的總抽水 須扣除 房主分成
                .ForMember(d => d.GameSplitGold, o => o.MapFrom(s => Formatter.GetAmount(s.GameSplitGold)))
                .ForMember(d => d.GameSplit, o => o.MapFrom(s => Formatter.GetPercentage(s.GameSplit)))
                .ForMember(d => d.GaSplitGold, o => o.MapFrom(s => Formatter.GetAmount(s.GaSplitGold)))
                .ForMember(d => d.GaSplit, o => o.MapFrom(s => Formatter.GetPercentage(s.GaSplit)))
                .ForMember(d => d.AgentSplitGold, o => o.MapFrom(s => Formatter.GetAmount(s.AgentSplitGold)))
                .ForMember(d => d.AgentSplit, o => o.MapFrom(s => Formatter.GetPercentage(s.AgentSplit)));
            #endregion

            #region AgentManagementProfit
            CreateMap<Poker.CMS.Report.Infrastructure.Entities.MongoDB.AgentProfit, Poker.CMS.Report.Api.Models.Api.Response.AgentManagement.AgentManagementProfit>()
                .IncludeBase<Poker.CMS.Report.Infrastructure.Entities.MongoDB.AgentProfit, Poker.CMS.Report.Api.Models.Api.Response.BaseProfitResponse>() // Base 欄位
                .ForMember(d => d.AllRakeGold, o => o.MapFrom(s => Formatter.GetAmount(s.RakeGoldExcludingHostShare))) // 代理的總抽水 須扣除 房主分成
                .ForMember(d => d.AgentSplitGold, o => o.MapFrom(s => Formatter.GetAmount(s.AgentSplitGold)))
                .ForMember(d => d.AgentSplit, o => o.MapFrom(s => Formatter.GetPercentage(s.AgentSplit)));
            #endregion

            #region GameManagementProfit
            CreateMap<Poker.CMS.Report.Infrastructure.Entities.MongoDB.AgentProfit, Poker.CMS.Report.Api.Models.Api.Response.GameManagement.GameManagementProfit>()
                .IncludeBase<Poker.CMS.Report.Infrastructure.Entities.MongoDB.AgentProfit, Poker.CMS.Report.Api.Models.Api.Response.BaseProfitResponse>() // Base 欄位
                .ForMember(d => d.AllRakeGold, o => o.MapFrom(s => Formatter.GetAmount(s.AllRakeGold)))
                .ForMember(d => d.GameSplitGold, o => o.MapFrom(s => Formatter.GetAmount(s.GameSplitGold)))
                .ForMember(d => d.GameSplit, o => o.MapFrom(s => Formatter.GetPercentage(s.GameSplit)))
                .ForMember(d => d.GaSplitGold, o => o.MapFrom(s => Formatter.GetAmount(s.GaSplitGold)))
                .ForMember(d => d.GaSplit, o => o.MapFrom(s => s.RecordType == RecordType.Error ? "--" : Formatter.GetPercentage(s.GaSplit)))
                .ForMember(d => d.MasterSplitGold, o => o.MapFrom(s => Formatter.GetAmount(s.MasterSplitGold)))
                .ForMember(d => d.MasterSplit, o => o.MapFrom(s => Formatter.GetPercentage(s.MasterSplit)))
                .ForMember(d => d.RakeGoldExcludingHostShare, o => o.MapFrom(s => Formatter.GetAmount(s.RakeGoldExcludingHostShare)));
            #endregion

            #region BaseShopResponse
            CreateMap<IQueryShop, DTO.Shop.Filter>()
                .ForMember(dest => dest.Search, opt => opt.MapFrom(src => src.Search));

            CreateMap<QueryGaManagementShop, DTO.Shop.Filter>()
                .ForMember(dest => dest.StartDateTime,
                    opt => opt.MapFrom(src => DateTime.Parse(src.StartDateTime)))
                .ForMember(dest => dest.EndDateTime,
                    opt => opt.MapFrom(src => DateTime.Parse(src.EndDateTime)))
                .ForMember(dest => dest.DateMode,
                            opt => opt.MapFrom(scr => MappingHelpers.GetQueryDateMode(scr.DateMode)))
                .ForMember(dest => dest.Search, opt => opt.MapFrom(src => src.Search))
                .ForMember(dest => dest.SortDTO, opt => opt.MapFrom(src => new SortDTO
                {
                    Sort = src.Sort,
                    SortDir = src.SortDir,
                    Start = src.Start,
                    Length = src.Length,
                }));

            CreateMap<QueryAgentManagementShop, DTO.Shop.Filter>()
                .ForMember(dest => dest.StartDateTime,
                    opt => opt.MapFrom(src => DateTime.Parse(src.StartDateTime)))
                .ForMember(dest => dest.EndDateTime,
                    opt => opt.MapFrom(src => DateTime.Parse(src.EndDateTime)))
                .ForMember(dest => dest.DateMode,
                            opt => opt.MapFrom(scr => MappingHelpers.GetQueryDateMode(scr.DateMode)))
                .ForMember(dest => dest.Search, opt => opt.MapFrom(src => src.Search))
                .ForMember(dest => dest.SortDTO, opt => opt.MapFrom(src => new SortDTO
                {
                    Sort = src.Sort,
                    SortDir = src.SortDir,
                    Start = src.Start,
                    Length = src.Length,
                }));

            CreateMap<QueryGameManagementShop, DTO.Shop.Filter>()
                .ForMember(dest => dest.StartDateTime,
                    opt => opt.MapFrom(src => DateTime.Parse(src.StartDateTime)))
                .ForMember(dest => dest.EndDateTime,
                    opt => opt.MapFrom(src => DateTime.Parse(src.EndDateTime)))
                .ForMember(dest => dest.DateMode,
                            opt => opt.MapFrom(scr => MappingHelpers.GetQueryDateMode(scr.DateMode)))
                .ForMember(dest => dest.Search, opt => opt.MapFrom(src => src.Search))
                .ForMember(dest => dest.SortDTO, opt => opt.MapFrom(src => new SortDTO
                {
                    Sort = src.Sort,
                    SortDir = src.SortDir,
                    Start = src.Start,
                    Length = src.Length,
                }));

            CreateMap<Poker.CMS.Report.Infrastructure.Entities.MongoDB.ShopEarning, Poker.CMS.Report.Api.Models.Api.Response.BaseShopResponse>()
                .ForMember(d => d.OrderId, o => o.MapFrom(s => s.OrderId))
                .ForMember(d => d.AgentName, o => o.MapFrom(s => s.AgentName))
                .ForMember(d => d.Account, o => o.MapFrom(s => s.Account))
                .ForMember(d => d.Nickname, o => o.MapFrom(s => s.Nickname))
                .ForMember(d => d.ProductId, o => o.MapFrom(s => s.ProductId))
                .ForMember(d => d.ProductName, o => o.MapFrom(s => s.ProductName))
                .ForMember(d => d.CreateTime, o => o.MapFrom(s => Formatter.GetLocalDateTime(s.CreateTime)))
                .ForMember(d => d.Gold, o => o.MapFrom(s => Formatter.GetAmount(s.Gold)));
            #endregion

            #region GaManagementShop
            CreateMap<Poker.CMS.Report.Infrastructure.Entities.MongoDB.ShopEarning, Poker.CMS.Report.Api.Models.Api.Response.GaManagement.GaManagementShop>()
                .IncludeBase<Poker.CMS.Report.Infrastructure.Entities.MongoDB.ShopEarning, Poker.CMS.Report.Api.Models.Api.Response.BaseShopResponse>() // Base 欄位
                .ForMember(d => d.GameSplitGold, o => o.MapFrom(s => Formatter.GetAmount(s.GameSplitGold)))
                .ForMember(d => d.GameSplit, o => o.MapFrom(s => Formatter.GetPercentage(s.GameSplit)))
                .ForMember(d => d.GaSplitGold, o => o.MapFrom(s => Formatter.GetAmount(s.GaSplitGold)))
                .ForMember(d => d.GaSplit, o => o.MapFrom(s => Formatter.GetPercentage(s.GaSplit)))
                .ForMember(d => d.AgentSplitGold, o => o.MapFrom(s => Formatter.GetAmount(s.AgentSplitGold)))
                .ForMember(d => d.AgentSplit, o => o.MapFrom(s => Formatter.GetPercentage(s.AgentSplit)));
            #endregion

            #region AgentManagementShop
            CreateMap<Poker.CMS.Report.Infrastructure.Entities.MongoDB.ShopEarning, Poker.CMS.Report.Api.Models.Api.Response.AgentManagement.AgentManagementShop>()
                .IncludeBase<Poker.CMS.Report.Infrastructure.Entities.MongoDB.ShopEarning, Poker.CMS.Report.Api.Models.Api.Response.BaseShopResponse>() // Base 欄位
                .ForMember(d => d.AgentSplitGold, o => o.MapFrom(s => Formatter.GetAmount(s.AgentSplitGold)))
                .ForMember(d => d.AgentSplit, o => o.MapFrom(s => Formatter.GetPercentage(s.AgentSplit)));
            #endregion

            #region GameManagementShop
            CreateMap<Poker.CMS.Report.Infrastructure.Entities.MongoDB.ShopEarning, Poker.CMS.Report.Api.Models.Api.Response.GameManagement.GameManagementShop>()
                .IncludeBase<Poker.CMS.Report.Infrastructure.Entities.MongoDB.ShopEarning, Poker.CMS.Report.Api.Models.Api.Response.BaseShopResponse>() // Base 欄位
                .ForMember(d => d.GameSplitGold, o => o.MapFrom(s => Formatter.GetAmount(s.GameSplitGold)))
                .ForMember(d => d.GameSplit, o => o.MapFrom(s => Formatter.GetPercentage(s.GameSplit)))
                .ForMember(d => d.GaSplitGold, o => o.MapFrom(s => Formatter.GetAmount(s.GaSplitGold)))
                .ForMember(d => d.GaSplit, o => o.MapFrom(s => Formatter.GetPercentage(s.GaSplit)));
            #endregion

            #region BaseEvCashResponse
            CreateMap<IQueryEvCash, DTO.EvCash.Filter>()
                .ForMember(dest => dest.Search, opt => opt.MapFrom(src => src.Search))
                .ForMember(dest => dest.IncomeType, opt => opt.MapFrom(src => src.IncomeType));

            CreateMap<QueryGaManagementEvCash, DTO.EvCash.Filter>()
                .ForMember(dest => dest.StartDateTime,
                    opt => opt.MapFrom(src => DateTime.Parse(src.StartDateTime)))
                .ForMember(dest => dest.EndDateTime,
                    opt => opt.MapFrom(src => DateTime.Parse(src.EndDateTime)))
                .ForMember(dest => dest.DateMode,
                            opt => opt.MapFrom(scr => MappingHelpers.GetQueryDateMode(scr.DateMode)))
                .ForMember(dest => dest.Search, opt => opt.MapFrom(src => src.Search))
                .ForMember(dest => dest.SortDTO, opt => opt.MapFrom(src => new SortDTO
                {
                    Sort = src.Sort,
                    SortDir = src.SortDir,
                    Start = src.Start,
                    Length = src.Length,
                }));

            CreateMap<QueryAgentManagementEvCash, DTO.EvCash.Filter>()
                .ForMember(dest => dest.StartDateTime,
                    opt => opt.MapFrom(src => DateTime.Parse(src.StartDateTime)))
                .ForMember(dest => dest.EndDateTime,
                    opt => opt.MapFrom(src => DateTime.Parse(src.EndDateTime)))
                .ForMember(dest => dest.DateMode,
                            opt => opt.MapFrom(scr => MappingHelpers.GetQueryDateMode(scr.DateMode)))
                .ForMember(dest => dest.Search, opt => opt.MapFrom(src => src.Search))
                .ForMember(dest => dest.SortDTO, opt => opt.MapFrom(src => new SortDTO
                {
                    Sort = src.Sort,
                    SortDir = src.SortDir,
                    Start = src.Start,
                    Length = src.Length,
                }));

            CreateMap<QueryGameManagementEvCash, DTO.EvCash.Filter>()
                .ForMember(dest => dest.StartDateTime,
                    opt => opt.MapFrom(src => DateTime.Parse(src.StartDateTime)))
                .ForMember(dest => dest.EndDateTime,
                    opt => opt.MapFrom(src => DateTime.Parse(src.EndDateTime)))
                .ForMember(dest => dest.DateMode,
                            opt => opt.MapFrom(scr => MappingHelpers.GetQueryDateMode(scr.DateMode)))
                .ForMember(dest => dest.Search, opt => opt.MapFrom(src => src.Search))
                .ForMember(dest => dest.SortDTO, opt => opt.MapFrom(src => new SortDTO
                {
                    Sort = src.Sort,
                    SortDir = src.SortDir,
                    Start = src.Start,
                    Length = src.Length,
                }));

            CreateMap<Poker.CMS.Report.Infrastructure.Entities.MongoDB.EvEarning, Poker.CMS.Report.Api.Models.Api.Response.BaseEvCashResponse>()
                .ForMember(d => d.Id, o => o.MapFrom(s => s.Id.ToString()))
                .ForMember(d => d.GaName, o => o.MapFrom(s => s.GaName))
                .ForMember(d => d.GaCompanyName, o => o.MapFrom(s => s.GaCompanyName))
                .ForMember(d => d.AgentName, o => o.MapFrom(s => s.AgentName))
                .ForMember(d => d.AgentCompanyName, o => o.MapFrom(s => s.AgentCompanyName))
                .ForMember(d => d.IncomeType, o => o.MapFrom(s => (IncomeType)s.IncomeType))
                .ForMember(d => d.IncomeTypeName, o => o.MapFrom(s => s.IncomeType.GetText()))
                .ForMember(d => d.RoundId, o => o.MapFrom(s => s.RoundId))
                .ForMember(d => d.Account, o => o.MapFrom(s => s.Account))
                .ForMember(d => d.TotalProfit, o => o.MapFrom(s => Formatter.GetAmount(s.AllGold)))
                .ForMember(d => d.GoldType, o => o.MapFrom(s => (GoldType)s.GoldType))
                .ForMember(d => d.GoldTypeName, o => o.MapFrom(s => localizer["usd"]))
                .ForMember(d => d.SeaType, o => o.MapFrom(s => (SeaType)s.SeaType))
                .ForMember(d => d.SeaTypeName, o => o.MapFrom(s =>
                    $"{(s.SeaType.HasValue ? EnumCacheHelper.SeaTypeText[(SeaType)s.SeaType] : string.Empty)}/" +
                    $"{EnumCacheHelper.ServerDesc[(ServerId)s.ServerId]}/" +
                    $"{(s.TableType.HasValue ? EnumCacheHelper.TableTypeText[(TableType)s.TableType] : string.Empty)}"
                ))
                .ForMember(d => d.SettlementStatus, o => o.MapFrom(_ => 1))
                .ForMember(d => d.SettlementStatusName, o => o.MapFrom(_ => localizer["settled"]))
                .ForMember(d => d.CreateTime, o => o.MapFrom(s => Formatter.GetLocalDateTime(s.CreateTime)));
            #endregion

            #region GaManagementEvCash
            CreateMap<Poker.CMS.Report.Infrastructure.Entities.MongoDB.EvEarning, Poker.CMS.Report.Api.Models.Api.Response.GaManagement.GaManagementEvCash>()
                .IncludeBase<Poker.CMS.Report.Infrastructure.Entities.MongoDB.EvEarning, Poker.CMS.Report.Api.Models.Api.Response.BaseEvCashResponse>() // Base 欄位
                .ForMember(d => d.GameSplitGold, o => o.MapFrom(s => Formatter.GetAmount(s.GameSplitGold)))
                .ForMember(d => d.GameSplit, o => o.MapFrom(s => Formatter.GetPercentage(s.GameSplit)))
                .ForMember(d => d.GaSplitGold, o => o.MapFrom(s => Formatter.GetAmount(s.GaSplitGold)))
                .ForMember(d => d.GaSplit, o => o.MapFrom(s => Formatter.GetPercentage(s.GaSplit)))
                .ForMember(d => d.AgentSplitGold, o => o.MapFrom(s => Formatter.GetAmount(s.AgentSplitGold)))
                .ForMember(d => d.AgentSplit, o => o.MapFrom(s => Formatter.GetPercentage(s.AgentSplit)));
            #endregion

            #region AgentManagementEvCash
            CreateMap<Poker.CMS.Report.Infrastructure.Entities.MongoDB.EvEarning, Poker.CMS.Report.Api.Models.Api.Response.AgentManagement.AgentManagementEvCash>()
                .IncludeBase<Poker.CMS.Report.Infrastructure.Entities.MongoDB.EvEarning, Poker.CMS.Report.Api.Models.Api.Response.BaseEvCashResponse>() // Base 欄位
                .ForMember(d => d.AgentSplitGold, o => o.MapFrom(s => Formatter.GetAmount(s.AgentSplitGold)))
                .ForMember(d => d.AgentSplit, o => o.MapFrom(s => Formatter.GetPercentage(s.AgentSplit)));
            #endregion

            #region GameManagementEvCash
            CreateMap<Poker.CMS.Report.Infrastructure.Entities.MongoDB.EvEarning, Poker.CMS.Report.Api.Models.Api.Response.GameManagement.GameManagementEvCash>()
                .IncludeBase<Poker.CMS.Report.Infrastructure.Entities.MongoDB.EvEarning, Poker.CMS.Report.Api.Models.Api.Response.BaseEvCashResponse>() // Base 欄位
                .ForMember(d => d.EvFee, o => o.MapFrom(s => "1%"))
                .ForMember(d => d.EvServiceFee, o => o.MapFrom(s => Formatter.GetAmount(s.EvServiceFee)))
                .ForMember(d => d.GameSplit, o => o.MapFrom(s => Formatter.GetPercentage(s.GameSplit)))
                .ForMember(d => d.GameSplitGold, o => o.MapFrom(s => Formatter.GetAmount(s.GameSplitGold)))
                .ForMember(d => d.GaSplitGold, o => o.MapFrom(s => Formatter.GetAmount(s.GaSplitGold)))
                .ForMember(d => d.GaSplit, o => o.MapFrom(s => Formatter.GetPercentage(s.GaSplit)));
            #endregion
        }
    }
}