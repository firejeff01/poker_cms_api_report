using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.RoundSeatLog
{
    public class RoundSeatLog : RoundSeatLogBase
    {
        /// <summary>
        /// 這筆資料的唯一識別 id
        /// </summary>
        [JsonPropertyName("id")]
        public required string Id { get; set; }


        /// <summary>
        /// 池底總額
        /// </summary>
        [JsonPropertyName("pots_all_gold")]
        public required string PotsAllGold { get; set; }

        /// <summary>
        /// 初始玩家餘額
        /// </summary>
        [JsonPropertyName("gold_old")]
        public required string GoldOld { get; set; }

        /// <summary>
        /// 玩家輸贏
        /// </summary>
        [JsonPropertyName("gold_add")]
        public required string GoldAdd { get; set; }

        /// <summary>
        /// 最終玩家餘額
        /// </summary>
        [JsonPropertyName("gold_new")]
        public required string GoldNew { get; set; }

        /// <summary>
        /// 貢獻度
        /// </summary>
        [JsonPropertyName("contribution")]
        public required string Contribution { get; set; }

        /// <summary>
        /// 貢獻度百分比 第1行
        /// </summary>
        [JsonPropertyName("contribution_ratio_1")]
        public required string ContributionRatio1 { get; set; }

        /// <summary>
        /// 貢獻度百分比 第2行
        /// </summary>
        [JsonPropertyName("contribution_ratio_2")]
        public required string ContributionRatio2 { get; set; }

        /// <summary>
        /// 抽水 例如 0.0029
        /// </summary>
        [JsonPropertyName("rake_gold")]
        public required string RakeGold { get; set; }

        /// <summary>
        /// EV 提現 (舊的叫做 buy_ev_gold_value)
        /// </summary>
        [JsonPropertyName("buy_ev_gold")]
        public required string BuyEvGold { get; set; }

        /// <summary>
        /// 牌局的總抽水金額
        /// </summary>
        [JsonPropertyName("round_rake_gold")]
        public required string RoundRakeGold { get; set; }

        /// <summary>
        /// 公牌2
        /// </summary>
        [JsonPropertyName("board_card_1")]
        public required string BoardCard1 { get; set; }

        /// <summary>
        /// 公牌3
        /// </summary>
        [JsonPropertyName("board_card_2")]
        public required string BoardCard2 { get; set; }

        /// <summary>
        /// 玩法
        /// </summary>
        [JsonPropertyName("game_type")]
        public required string GameType { get; set; }
    }
}