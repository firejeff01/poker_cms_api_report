using AutoMapper;
using Microsoft.Extensions.Localization;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Report.Api.Models.Api.Response.AgentProfit;
using Poker.CMS.Report.Api.Models.Api.Response.GAProfit;
using Poker.CMS.Report.Domain.Helpers;
using Poker.CMS.Report.Domain.Services.Interface;
using ApiResponse = Poker.CMS.Report.Api.Models.Api.Response;
using MongoDBData = Poker.CMS.Report.Infrastructure.Entities.MongoDB;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    /// <summary>
    /// 代理盈虧 總代理盈虧共用的 base AppService
    /// </summary>
    public class AgentProfitAppServiceBase
    {
        private readonly IStringLocalizer<AgentProfitAppServiceBase> _localizer;
        private readonly IMapper _mapper;
        private readonly IRoundLogService _roundLogService;

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentProfitAppServiceBase"/> class.
        /// </summary>
        /// <param name="localizer">The localizer.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="roundLogService">The round log service.</param>
        public AgentProfitAppServiceBase(
            IStringLocalizer<AgentProfitAppServiceBase> localizer,
            IMapper mapper,
            IRoundLogService roundLogService)
        {
            _localizer = localizer;
            _mapper = mapper;
            _roundLogService = roundLogService;
        }

        /// <summary>
        /// 轉換成 PDF 內容model
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task<AgentProfitPDFContent> ConvertToPDFContentAsync(MongoDBData.AgentProfitOld data)
        {
            return _mapper.Map<AgentProfitPDFContent>(await ConvertToPDFContentGAAsync(data));
        }

        /// <summary>
        /// 轉換成 PDF 內容model
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task<GAProfitPDFContent> ConvertToPDFContentGAAsync(MongoDBData.AgentProfitOld data)
        {
            var result = new GAProfitPDFContent
            {
                GaName = data.GaName,
                GaCompanyName = data.GaCompanyName,
                AgentName = data.AgentName,
                CompanyName = data.CompanyName,
                RoundId = data.RoundId,
                IncomeType = _localizer[data.IncomeType],
                IncomeGold = Formatter.GetAmount(data.IncomeGold),
                IncomeSplit = Formatter.GetPercentage(data.IncomeSplit),
                AgentSplitGold = Formatter.FormatPositiveAmount((IncomeType)data.IncomeTypeEnum, data.AgentSplitGold),
                AgentSplitGoldDel = Formatter.FormatNegativeAmount((IncomeType)data.IncomeTypeEnum, data.AgentSplitGold),
                CreateTime = Formatter.GetLocalDateTime(data.CreateTime),
                SettlementStatusName = _localizer["settled"],
                GoldTypeString = _localizer["Coin"],
                GASplit = Formatter.GetPercentage(data.GaSplit),
                GASplitGold = Formatter.FormatPositiveAmount((IncomeType)data.IncomeTypeEnum, data.GASplitGold),
                GASplitGoldDel = Formatter.FormatNegativeAmount((IncomeType)data.IncomeTypeEnum, data.GASplitGold),
                SplitGold = Formatter.GetAmount(data.SplitGold),
                Account = data.Account ?? "--"
            };

            var roundLog = await _roundLogService.GetAsync(data.RoundId);
            if (roundLog != null)
            {
                result.RoundBelong = $"{((SeaType)roundLog.SeaType).GetLocalizedDescription()}/{((ServerId)data.ServerId).GetDescription()}/{((TableType)roundLog.IsPublic).GetLocalizedDescription()}";
            }

            return result;
        }

        /// <summary>
        /// Converts to API data.
        /// </summary>
        /// <param name="list">The list.</param>
        /// <returns></returns>
        public List<ApiResponse.AgentProfit.AgentProfit> ConvertToApiData(IEnumerable<MongoDBData.AgentProfitOld> list)
        {
            return _mapper.Map<List<ApiResponse.AgentProfit.AgentProfit>>(ConvertToApiDataGA(list));
        }

        /// <summary>
        /// Converts to API data ga.
        /// </summary>
        /// <param name="list">The list.</param>
        /// <returns></returns>
        public List<GAProfit> ConvertToApiDataGA(IEnumerable<MongoDBData.AgentProfitOld> list)
        {
            var result = new List<GAProfit>();
            foreach (var item in list)
            {
                var record = new GAProfit
                {
                    Id = item.Id.ToString(),
                    GaName = item.GaName,
                    GaCompanyName = item.GaCompanyName,
                    AgentName = item.AgentName,
                    CompanyName = item.CompanyName,
                    RoundId = item.RoundId,
                    IncomeType = (IncomeType)item.IncomeTypeEnum,
                    IncomeTypeName = _localizer[item.IncomeType],
                    IncomeGold = Formatter.GetAmountValue(item.IncomeGold),
                    IncomeSplit = Formatter.GetPercentage(item.IncomeSplit),
                    AgentSplit = Formatter.GetPercentage(item.IncomeSplit),
                    AgentSplitGold = Formatter.FormatPositiveAmountDecimal((IncomeType)item.IncomeTypeEnum, item.AgentSplitGold),
                    AgentSplitGoldDel = Formatter.FormatNegativeAmountDecimal((IncomeType)item.IncomeTypeEnum, item.AgentSplitGold),
                    ServerId = (ServerId)item.ServerId,
                    GameName = EnumCacheHelper.ServerText[(ServerId)item.ServerId],
                    GameNickName = EnumCacheHelper.ServerDesc[(ServerId)item.ServerId],
                    CreateTime = Formatter.GetLocalDateTime(item.CreateTime),
                    GoldType = (GoldType)item.GoldType,
                    GoldTypeName = _localizer["usd"],
                    SeaType = item.SeaType,
                    SeaTypeName = item.SeaType == null ? string.Empty : EnumCacheHelper.ServerText[(ServerId)item.ServerId],
                    TableType = item.TableType,
                    GaSplit = Formatter.GetPercentage(item.GaSplit),
                    GaSplitGold = Formatter.FormatPositiveAmountDecimal((IncomeType)item.IncomeTypeEnum, item.GASplitGold),
                    GaSplitGoldDel = Formatter.FormatNegativeAmountDecimal((IncomeType)item.IncomeTypeEnum, item.GASplitGold),
                    SettlementStatusName = _localizer["settled"],
                    SplitGold = Formatter.GetAmountValue(item.SplitGold),
                    Account = item.Account ?? "--",
                    
                    RoundBelong = $"{(item.SeaType.HasValue ? EnumCacheHelper.SeaTypeText[(SeaType)item.SeaType] : string.Empty)}/" +
                                                     $"{EnumCacheHelper.ServerDesc[(ServerId)item.ServerId]}/" +
                                                     $"{(item.TableType.HasValue ? EnumCacheHelper.TableTypeText[(TableType)item.TableType] : string.Empty)}"
                };

                result.Add(record);
            }

            return result;
        }
    }
}