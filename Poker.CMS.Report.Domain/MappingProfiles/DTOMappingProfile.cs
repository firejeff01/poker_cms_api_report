using AutoMapper;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using AgentProfit_SummaryData = Poker.CMS.Report.Domain.DTOs.AgentProfit.SummaryData;
using DepositLog_SummaryData = Poker.CMS.Report.Domain.DTOs.DepositLog.SummaryData;
using EVCashoutLog_SummaryData = Poker.CMS.Report.Domain.DTOs.EVCashoutLog.SummaryData;
using Filter = Poker.CMS.Report.Domain.DTOs.PlayerGameLog.Filter;
using HostProfitLog_SummaryData = Poker.CMS.Report.Domain.DTOs.HostProfitLog.SummaryData;
using ProfitLog_SummaryData = Poker.CMS.Report.Domain.DTOs.ProfitLog.SummaryData;
using RoundCount_Filter = Poker.CMS.Report.Domain.DTOs.RoundCount.Filter;
using RoundSeatLog_Filter = Poker.CMS.Report.Domain.DTOs.RoundSeatLog.Filter;
using RoundSeatLog_SummaryData = Poker.CMS.Report.Domain.DTOs.RoundSeatLog.SummaryData;
using StoreTradeLog_SummaryData = Poker.CMS.Report.Domain.DTOs.StoreTradeLog.SummaryData;
using SummaryData = Poker.CMS.Report.Domain.DTOs.TableProfitLog.SummaryData;

namespace Poker.CMS.Report.Domain.MappingProfiles
{
    /// <summary>
    /// summary mapping for mongoDB vs DTO
    /// </summary>
    public class DTOMappingProfile : Profile
    {
        public DTOMappingProfile()
        {
            CreateMap<TableProfitLogSummary, SummaryData>();
            CreateMap<SummaryData, TableProfitLogSummary>();

            CreateMap<StoreTradeLogSummary, StoreTradeLog_SummaryData>();
            CreateMap<StoreTradeLog_SummaryData, StoreTradeLogSummary>();

            CreateMap<HostProfitLogSummary, HostProfitLog_SummaryData>();
            CreateMap<HostProfitLog_SummaryData, HostProfitLogSummary>();

            CreateMap<EVCashoutLogSummary, EVCashoutLog_SummaryData>();
            CreateMap<EVCashoutLog_SummaryData, EVCashoutLogSummary>();

            CreateMap<ProfitLogSummary, ProfitLog_SummaryData>();
            CreateMap<ProfitLog_SummaryData, ProfitLogSummary>();

            CreateMap<RoundSeatLogSummary, RoundSeatLog_SummaryData>();
            CreateMap<RoundSeatLog_SummaryData, RoundSeatLogSummary>();

            CreateMap<DTOs.PlayerTransfer.SummaryData, AgentTransferSummary>();
            CreateMap<AgentTransferSummary, DTOs.PlayerTransfer.SummaryData>();

            CreateMap<AgentProfitSummary, AgentProfit_SummaryData>();
            CreateMap<AgentProfit_SummaryData, AgentProfitSummary>();

            CreateMap<DepositLogSummary, DepositLog_SummaryData>();
            CreateMap<DepositLog_SummaryData, DepositLogSummary>();

            CreateMap<Filter, RoundCount_Filter>();
            CreateMap<RoundSeatLog_Filter, Filter>();
        }
    }
}