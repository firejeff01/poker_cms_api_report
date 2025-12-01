using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.BetLog
{
    /// <summary>
    /// 代理商玩家投注記錄
    /// </summary>
    public class BetLogForAgent
    {
        /// <summary>
        /// 注單號
        /// </summary>
        [JsonPropertyName("Bet_id")]
        public string BetId { get; set; }

        /// <summary>
        /// 玩家帳號
        /// </summary>
        [JsonPropertyName("Account")]
        public string Account { get; set; }

        /// <summary>
        /// 牌局結束時間
        /// </summary>
        [JsonPropertyName("Date_time")]
        public long RoundEndTime { get; set; }

        /// <summary>
        /// 牌局編號
        /// </summary>
        [JsonPropertyName("Round_id")]
        public string RoundId { get; set; }

        /// <summary>
        /// 玩法
        /// </summary>
        [JsonPropertyName("Game_name")]
        public string GameType { get; set; }

        /// <summary>
        /// 玩家輸贏
        /// </summary>
        [JsonPropertyName("Gold_add")]
        public long GoldAdd { get; set; }

        /// <summary>
        /// 池底總額
        /// </summary>
        [JsonPropertyName("Pots")]
        public long PotsAllGold { get; set; }

        /// <summary>
        /// 下注金額
        /// </summary>
        [JsonPropertyName("Bets")]
        public long Bets { get; set; }

        /// <summary>
        /// 手牌
        /// </summary>
        [JsonPropertyName("Hands_card")]
        public string Card { get; set; }

        /// <summary>
        /// 公牌1
        /// </summary>
        [JsonPropertyName("Board_card_0")]
        public string BoardCard0 { get; set; }

        /// <summary>
        /// 公牌2
        /// </summary>
        [JsonPropertyName("Board_card_1")]
        public string BoardCard1 { get; set; }

        /// <summary>
        /// 公牌3
        /// </summary>
        [JsonPropertyName("Board_card_2")]
        public string BoardCard2 { get; set; }

        /// <summary>
        /// EV 盈虧
        /// </summary>
        [JsonPropertyName("EV_revenue")]
        public long EvRevenue { get; set; }

        /// <summary>
        /// EV分成比例
        /// </summary>
        [JsonPropertyName("EV_split")]
        public long EVSplit { get; set; }

        /// <summary>
        /// 玩家該局抽水
        /// </summary>
        [JsonPropertyName("Rake_gold")]
        public long RakeGold { get; set; }

        /// <summary>
        /// 玩家該局抽水分成比例
        /// </summary>
        [JsonPropertyName("Rake_split")]
        public long RakeSplit { get; set; }

        /// <summary>
        /// 總抽水比例(玩家該局抽水比例)
        /// </summary>
        [JsonPropertyName("Rake")]
        public long Rake { get; set; }

        /// <summary>
        /// 總抽水金額(玩家該局實際被抽的總金額)
        /// </summary>
        [JsonPropertyName("Rake_amount")]
        public long RakeAmount { get; set; }
    }
}