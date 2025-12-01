using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.ReportFactory.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Filter = Poker.CMS.Report.Domain.DTOs.PlayerTradeLog.Filter;

namespace Poker.CMS.Report.Domain.Services.ReportFactory
{
    public class PlayerTradeLogService : IFilterDefinitionFactory<GoldLog, Filter>, IPlayerTradeLogService
    {
        public PlayerTradeLogService()
        {
        }

        // 跟玩家交易記錄相關的金幣變動原因列表
        private static readonly List<GoldCause> TradeGoldCauseList = new List<GoldCause>
        {
            GoldCause.Settle,             // 牌局結算
			GoldCause.ShopConsume,        // 商城消費
			GoldCause.ShopIncome,         // 商城取得
			GoldCause.FirstBuyBouns,      // 首次消費贈送
			GoldCause.EvCashOutIncome,    // EV保險收益
			GoldCause.WinEvCashOut,       // 贏牌(EV保險收益)
			GoldCause.BuyTimeBank,        // 購買時間銀行
			GoldCause.BuyTimeBankRefund,  // 購買時間銀行退款
			GoldCause.OpenPrivateRoom,    // 開私人房
			GoldCause.WithdrawalByMaster, // 房主提領
			GoldCause.IsirAddCoin,        // 機器人補幣
			GoldCause.GMAdjust,           // 管理者調整
            GoldCause.SingleWalletBuy,    // 從單一錢包取錢
            GoldCause.SingleWalletReturn  // 歸還給單一錢包
		};

        private static readonly List<GoldType> ValidGoldTypes = Enum.GetValues(typeof(GoldType))
                                                                    .Cast<GoldType>()
                                                                    .Where(g => g != GoldType.ExCoin)
                                                                    .ToList();

        public List<GoldCause> GetTradeGoldCauseList()
        {
            return TradeGoldCauseList;
        }

        /// <summary>
        /// 依據查詢條件取得 mongodb 的查詢條件
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public FilterDefinition<GoldLog> GetFilterDefinition(Filter filter)
        {
            var filterBuilder = Builders<GoldLog>.Filter;

            var filters = filterBuilder.Gte(x => x.CreateTime, filter.StartDateTime) &
                          filterBuilder.Lte(x => x.CreateTime, filter.EndDateTime) &
                          filterBuilder.In(x => x.Cause, TradeGoldCauseList) &
                          filterBuilder.In(x => x.GoldType, ValidGoldTypes);

            if (filter.GaId != null)
            {
                filters &= filterBuilder.Eq(x => x.GaId, filter.GaId);
            }

            if (filter.AgentId != null)
            {
                filters &= filterBuilder.Eq(x => x.AgentId, filter.AgentId);
            }

            // 若指定 Cause 篩選條件
            if (filter.GoldCause.HasValue)
            {
                filters &= filterBuilder.Eq(x => x.Cause, filter.GoldCause);
            }

            // 若指定 GoldType 篩選條件
            if (filter.GoldType.HasValue)
            {
                filters &= filterBuilder.Eq(x => x.GoldType, filter.GoldType);
            }

            if (!string.IsNullOrEmpty(filter.Search))
            {
                long? clientUid = long.TryParse(filter.Search, out var parsedClientUid) ? parsedClientUid : (long?)null;

                if (clientUid != null)
                {
                    var clientUidFilter = filterBuilder.Eq(x => x.ClientUid, clientUid.Value);
                    filters &= clientUidFilter;
                }
                else
                {
                    var nicknameFilter = filterBuilder.Eq(x => x.PlayerNickname, filter.Search);
                    filters &= nicknameFilter;
                }
            }

            return filters;
        }
    }
}