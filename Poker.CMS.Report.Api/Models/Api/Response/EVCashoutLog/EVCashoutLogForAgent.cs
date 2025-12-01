using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.EVCashoutLog
{
    public class EVCashoutLogForAgent
    {
        /// <summary>
        /// EV提線編號
        /// </summary>
        [JsonPropertyName("ID")]
        public long Id { get; set; }

        /// <summary>
        /// 牌桌號
        /// </summary>
        [JsonPropertyName("Table_id")]
        public long TableId { get; set; }

        /// <summary>
        /// 牌局編號
        /// </summary>
        [JsonPropertyName("Round_id")]
        public string RoundId { get; set; }

        /// <summary>
        /// 玩家編號(改帳號)
        /// </summary>
        [JsonPropertyName("Account")]
        public string Account { get; set; }

        /// <summary>
        /// 優勢帳號暱稱
        /// </summary>
        [JsonPropertyName("Nickname")]
        public string Nickname { get; set; }

        /// <summary>
        /// 牌局池底
        /// </summary>
        [JsonPropertyName("Side_pots")]
        public int SidePots { get; set; }

        /// <summary>
        /// 池底金額
        /// </summary>
        [JsonPropertyName("Pots")]
        public long Pots { get; set; }

        /// <summary>
        /// 手牌
        /// </summary>
        [JsonPropertyName("Hand_card")]
        public string HandCard { get; set; }

        /// <summary>
        /// 公牌
        /// </summary>
        [JsonPropertyName("Board_card")]
        public string BoardCard { get; set; }

        /// <summary>
        /// EV保險金額
        /// </summary>
        [JsonPropertyName("EV_cashout")]
        public long EvCashout { get; set; }

        /// <summary>
        /// EV收益
        /// </summary>
        [JsonPropertyName("EV_earnings")]
        public long EvEarnings { get; set; }

        /// <summary>
        /// 下注回合: 0=翻牌前; 1=翻牌圈; 2=轉牌圈; 3=合牌圈
        /// </summary>
        [JsonPropertyName("Round_type")]
        public int RoundType { get; set; }

        /// <summary>
        /// 勝率
        /// </summary>
        [JsonPropertyName("Win_rate")]
        public long WinRate { get; set; }

        /// <summary>
        /// EV提現狀態(是否購買EV)
        /// </summary>
        [JsonPropertyName("Is_buy")]
        public int IsBuy { get; set; }

        /// <summary>
        /// 牌局勝負
        /// </summary>
        [JsonPropertyName("Is_win")]
        public int IsWin { get; set; }

        /// <summary>
        /// 池底所獲(是否取得底池)
        /// </summary>
        [JsonPropertyName("Get_pots")]
        public int GetPots { get; set; }

        /// <summary>
        /// 購買時間(EV發生時間)
        /// </summary>
        [JsonPropertyName("Ev_time")]
        public long EvTime { get; set; }

        /// <summary>
        /// 牌局起始時間
        /// </summary>
        [JsonPropertyName("Round_start_time")]
        public long RoundStartTime { get; set; }

        /// <summary>
        /// 牌局結束時間
        /// </summary>
        [JsonPropertyName("Round_end_time")]
        public long RoundEndTime { get; set; }
    }
}
