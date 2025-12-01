using Poker.CMS.Report.Api.Attributes;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.EVCashoutLog
{
    public class EVCashoutLog
    {
        /// <summary>
        /// 這筆資料的唯一識別 id
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// 代理編號
        /// </summary>
        [JsonPropertyName("agent_name")]
        [Excel(sort: 1)]
        public required string AgentName { get; set; }

        /// <summary>
        /// 帳戶暱稱
        /// </summary>
        [JsonPropertyName("nickname")]
        [Excel(sort: 2)]
        public required string Nickname { get; set; }

        /// <summary>
        /// 代理商玩家編號
        /// </summary>
        [JsonPropertyName("account")]
        [Excel(sort: 3)]
        public required string Account { get; set; }

        /// <summary>
        /// 帳戶編號
        /// </summary>
        [JsonPropertyName("client_uid")]
        [Excel(sort: 4)]
        public required string ClientUid { get; set; }

        /// <summary>
        /// 牌局編號
        /// </summary>
        [JsonPropertyName("round_id")]
        [Excel(sort: 5)]
        public required string RoundId { get; set; }


        /// <summary>
        /// 牌局池底
        /// </summary>
        [JsonPropertyName("all_pots")]
        public int AllPots { get; set; }

        /// <summary>
        /// 牌局池底
        /// </summary>
        [JsonPropertyName("all_pots_name")]
        [Excel(sort: 6)]
        public required string AllPotsName { get; set; }

        /// <summary>
        /// 下注回合
        /// </summary>
        [JsonPropertyName("round_type")]
        public int RoundType { get; set; }

        /// <summary>
        /// 下注回合
        /// </summary>
        [JsonPropertyName("round_type_name")]
        [Excel(sort: 7)]
        public required string RoundTypeName { get; set; }

        /// <summary>
        /// 手牌
        /// </summary>
        [JsonPropertyName("hand_card")]
        [Excel(sort: 8)]
        public required string HandCard { get; set; }

        /// <summary>
        /// 公牌
        /// </summary>
        [JsonPropertyName("board_card")]
        [Excel(sort: 9)]
        public required string BoardCard { get; set; }

        /// <summary>
        /// 池底總額
        /// </summary>
        [JsonPropertyName("pots_all_gold")]
        [Excel(sort: 10)]
        public required string PotsAllGold { get; set; }

        /// <summary>
        /// EV提現
        /// </summary>
        [JsonPropertyName("ev_gold")]
        [Excel(sort: 11)]
        public required string EvGold { get; set; }

        /// <summary>
        /// EV收益
        /// </summary>
        [JsonPropertyName("ev_earnings")]
        [Excel(sort: 12)]
        public required string EvEarnings { get; set; }

        /// <summary>
        /// 勝率
        /// </summary>
        [JsonPropertyName("win_rate")]
        [Excel(sort: 13)]
        public required string WinRate { get; set; }

        /// <summary>
        /// EV提現狀態
        /// </summary>
        [JsonPropertyName("is_buy")]
        public int IsBuy { get; set; }

        /// <summary>
        /// EV提現狀態 文字描述
        /// </summary>
        /// <value>
        /// The name of the is buy.
        /// </value>
        [JsonPropertyName("is_buy_name")]
        [Excel(sort: 14)]
        public required string IsBuyName { get; set; }

        /// <summary>
        /// 牌局勝負
        /// </summary>
        [JsonPropertyName("is_win")]
        public int IsWin { get; set; }


        /// <summary>
        /// 牌局勝負 文字描述
        /// </summary>
        [JsonPropertyName("is_win_name")]
        [Excel(sort: 15)]
        public string IsWinName { get; set; }

        /// <summary>
        /// 池底所獲
        /// </summary>
        [JsonPropertyName("get_pots")]
        public int GetPots { get; set; }

        /// <summary>
        /// 池底所獲 文字描述
        /// </summary>
        /// <value>
        [JsonPropertyName("get_pots_name")]
        [Excel(sort: 16)]
        public string GetPotsName { get; set; }

        /// <summary>
        /// 購買時間
        /// </summary>
        [JsonPropertyName("ev_time")]
        [Excel(sort: 17)]
        public required string EvTime { get; set; }


    }
}
