using AutoMapper;
using Poker.CMS.Common.Api.Response.Internal;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;
using Entity = Poker.CMS.Report.Infrastructure.Entities;
using IId = Poker.CMS.Report.Infrastructure.Entities.Interface.IId;

namespace Poker.CMS.Report.Domain.MappingProfiles
{
    /// <summary>
    /// 從 mySQL 資料庫跟 MongoDB 資料庫之間的 Mapping
    /// </summary>
    public class DbMappingProfile : Profile
    {
        private readonly int denominator = 10000;
        public DbMappingProfile()
        {
            CreateMap<IId, IDbModel>()
            .ForMember(dest => dest.Pk, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<Entity.Texas.RoundLog, RoundLog>()
            .IncludeBase<IId, IDbModel>();

            CreateMap<Entity.Texas.RoundSeatLog, RoundSeatLog>()
            .IncludeBase<IId, IDbModel>()
            .ForMember(dest => dest.TableType, opt => opt.MapFrom(src => src.IsPublic))
            .ForMember(dest => dest.PreflopAllin, opt => opt.MapFrom(src => src.Fl))
            .ForMember(dest => dest.AllinSecs, opt => opt.MapFrom(src => src.AllInSec))
            .ForMember(dest => dest.AverageBetSeconds, opt => opt.MapFrom(src => src.AvgBetSec))
            .ForMember(dest => dest.AverageBetDeviationSeconds, opt => opt.MapFrom(src => src.AvgBetErrorSec));

            CreateMap<Entity.TexasEarnings.AgentEarnings, AgentProfitOld>()
            .IncludeBase<IId, IDbModel>()
            .ForMember(dest => dest.Source, opt => opt.MapFrom(_ => (int)AgentProfitSource.AgentEarning))
            .ForMember(dest => dest.IncomeType, opt => opt.MapFrom(_ => IncomeType.Game.GetDescription()))
            .ForMember(dest => dest.IncomeTypeEnum, opt => opt.MapFrom(_ => (int)IncomeType.Game))
            //.ForMember(dest => dest.IncomeGold, opt => opt.MapFrom(src => src.AgentRakeGold))
            .ForMember(dest => dest.IncomeGold, opt => opt.MapFrom(src => src.SubTotal))
            .ForMember(dest => dest.IncomeSplit, opt => opt.MapFrom(src => src.AgentSplit))
            .ForMember(dest => dest.SplitGold, opt => opt.MapFrom(src => src.SubTotal));

            // 新報表 - 代理盈虧
            CreateMap<Entity.TexasEarnings.AgentEarnings, AgentProfit>()
            .IncludeBase<IId, IDbModel>()
            .ForMember(dest => dest.RecordType, opt => opt.MapFrom(_ => (int)RecordType.Original))
            .ForMember(dest => dest.RakeGoldExcludingHostShare, opt => opt.MapFrom(src => src.SubTotal))
            .ForMember(dest => dest.AgentContributionSplit, opt => opt.MapFrom(src => src.AgentContribution))
            .ForMember(dest => dest.GameSplit, opt => opt.MapFrom(src => denominator - (src.CmsAgentGoldSplit + src.CmsGaGoldSplit)))
            .ForMember(dest => dest.AgentSplit, opt => opt.MapFrom(src => src.CmsAgentGoldSplit))
            .ForMember(dest => dest.AgentSplitGold, opt => opt.Ignore())
            .ForMember(dest => dest.GaSplit, opt => opt.MapFrom(src => src.CmsGaGoldSplit))
            .ForMember(dest => dest.GaSplitGold, opt => opt.Ignore());

            CreateMap<Entity.TexasEarnings.SystemEVEarnings, AgentProfitOld>()
            .IncludeBase<IId, IDbModel>()
            .ForMember(dest => dest.Source, opt => opt.MapFrom(_ => (int)AgentProfitSource.EvEarning))
            .ForMember(dest => dest.GaId, opt => opt.MapFrom(src => src.EvGaId))
            .ForMember(dest => dest.AgentId, opt => opt.MapFrom(src => src.EvAgentId))
            .ForMember(dest => dest.IncomeGold, opt => opt.MapFrom(src => src.EvAllGold))
            .ForMember(dest => dest.IncomeSplit, opt => opt.MapFrom(src => src.AgentEvSplit))
            .ForMember(dest => dest.CreateTime, opt => opt.MapFrom(src => src.RoundEndTime))
            .ForMember(dest => dest.GaSplit, opt => opt.MapFrom(src => src.GaEvSplit))
            .ForMember(dest => dest.AllRakeGold, opt => opt.MapFrom(src => src.EvAllGold))
            .ForMember(dest => dest.Uid, opt => opt.MapFrom(src => src.EvUid))
            .ForMember(dest => dest.IncomeType, opt => opt.MapFrom(src => GetEVIncomeType(src.AgentSplitGold).GetDescription()))
            .ForMember(dest => dest.IncomeTypeEnum, opt => opt.MapFrom(src => (int)GetEVIncomeType(src.AgentSplitGold)));

            // 新報表 - Ev Cash
            CreateMap<Entity.TexasEarnings.SystemEVEarnings, EvEarning>()
            .IncludeBase<IId, IDbModel>()
            .ForMember(dest => dest.GaId, opt => opt.MapFrom(src => src.EvGaId))
            .ForMember(dest => dest.AgentId, opt => opt.MapFrom(src => src.EvAgentId))
            .ForMember(dest => dest.AllGold, opt => opt.MapFrom(src => src.EvAllGold))
            .ForMember(dest => dest.EvServiceFee, opt => opt.MapFrom(src => src.EvServiceFee))
            .ForMember(dest => dest.CreateTime, opt => opt.MapFrom(src => src.RoundEndTime))
            .ForMember(dest => dest.Uid, opt => opt.MapFrom(src => src.EvUid))
            .ForMember(dest => dest.GameSplit, opt => opt.MapFrom(src => denominator - (src.CmsAgentEvSplit + src.CmsGaEvSplit)))
            .ForMember(dest => dest.AgentSplit, opt => opt.MapFrom(src => src.CmsAgentEvSplit))
            .ForMember(dest => dest.AgentSplitGold, opt => opt.Ignore())
            .ForMember(dest => dest.GaSplit, opt => opt.MapFrom(src => src.CmsGaEvSplit))
            .ForMember(dest => dest.GaSplitGold, opt => opt.Ignore());

            CreateMap<Entity.TexasSysLog.GoldLog, GoldLog>()
            .IncludeBase<IId, IDbModel>();

            CreateMap<Entity.TexasSysLog.DepositLog, DepositLog>()
            .IncludeBase<IId, IDbModel>();

            CreateMap<GoldLog, AgentTransfer>();

            CreateMap<Agent, AgentMargin>()
            .ForMember(dest => dest.Pk, opt => opt.MapFrom(src => (long)src.Id))
            .ForMember(dest => dest.GaId, opt => opt.MapFrom(src => src.GaId))
            .ForMember(dest => dest.PublicSeaJoin, opt => opt.MapFrom(src => src.JoinSeaFl))
            .ForMember(dest => dest.Margin, opt => opt.Ignore())
            .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<Entity.Texas.EVLog, EVCashoutLog>()
            .IncludeBase<IId, IDbModel>();

            CreateMap<Entity.TexasSysLog.GoldLog, HostProfitLog>()
            .IncludeBase<IId, IDbModel>()
            .ForMember(dest => dest.RakeAmounts, opt => opt.MapFrom(src =>
                src.Cause == (int)GoldCause.WithdrawalByMaster ? -src.GoldAdd : src.GoldAdd));

            CreateMap<Entity.TexasEarnings.ShopEarnings, StoreTradeLog>()
            .IncludeBase<IId, IDbModel>();

            CreateMap<Entity.TexasEarnings.ShopEarnings, ShopEarning>()
            .IncludeBase<IId, IDbModel>()
            .ForMember(dest => dest.GameSplit, opt => opt.MapFrom(src => denominator - (src.CmsAgentShopSplit + src.CmsGaShopSplit)))
            .ForMember(dest => dest.AgentSplit, opt => opt.MapFrom(src => src.CmsAgentShopSplit))
            .ForMember(dest => dest.AgentSplitGold, opt => opt.Ignore())
            .ForMember(dest => dest.GaSplit, opt => opt.MapFrom(src => src.CmsGaShopSplit))
            .ForMember(dest => dest.GaSplitGold, opt => opt.Ignore());

            CreateMap<Entity.TexasEarnings.AgentEarnings, RoundProfitLog>()
            .IncludeBase<IId, IDbModel>()
            .ForMember(dest => dest.RoundEndTime, opt => opt.MapFrom(src => src.CreateTime))
            .ForMember(dest => dest.RakeGold, opt => opt.MapFrom(src => src.AgentRakeGold));

            CreateMap<RoundSeatLog, PublicSeaTables>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<Entity.TexasSysLog.GoldLog, ProfitLog>()
            .IncludeBase<IId, IDbModel>()
            .ForMember(dest => dest.Pk, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.HostWithdrawal, opt => opt.MapFrom(src => src.Cause == (int)GoldCause.WithdrawalByMaster ? src.GoldAdd * -1 : 0))
            .ForMember(dest => dest.Deposit, opt => opt.MapFrom(src => src.Cause == (int)GoldCause.Deposit ? src.GoldAdd : 0))
            .ForMember(dest => dest.Withdrawal, opt => opt.MapFrom(src => src.Cause == (int)GoldCause.Withdrawal ? src.GoldAdd : 0))
            .ForMember(dest => dest.DateTime, opt => opt.MapFrom(src => src.CreateTime));
        }

        private static IncomeType GetEVIncomeType(long agentSplitGold)
        {
            if (agentSplitGold >= 0)
            {
                return IncomeType.EvIncome;
            }

            return IncomeType.EvCompensation;
        }
    }
}