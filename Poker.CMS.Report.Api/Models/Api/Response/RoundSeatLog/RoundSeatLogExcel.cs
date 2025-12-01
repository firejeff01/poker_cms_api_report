using System.Text.Json.Serialization;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Api.Attributes;

namespace Poker.CMS.Report.Api.Models.Api.Response.RoundSeatLog
{
    public class RoundSeatLogExcel : RoundSeatLogBase
    {
        /// <summary>
        /// 初始玩家餘額
        /// </summary>
        [JsonPropertyName("gold_old")]
        [Excel(key: "gold_old", excelTitle: "gold_old", sort: 13)]
        public decimal GoldOld { get; set; }

        /// <summary>
        /// 最終玩家餘額
        /// </summary>
        [JsonPropertyName("gold_new")]
        [Excel(key: "gold_new", excelTitle: "gold_new", sort: 14)]
        public decimal GoldNew { get; set; }

        /// <summary>
        /// 池底總額
        /// </summary>
        [JsonPropertyName("pots_all_gold")]
        [Excel(key: "pots_all_gold", excelTitle: "pots_all_gold", sort: 15)]
        public decimal PotsAllGold { get; set; }

        /// <summary>
        /// 玩家輸贏
        /// </summary>
        [JsonPropertyName("gold_add")]
        [Excel(key: "player_win/loss", excelTitle: "gold_add", sort: 16)]
        public decimal GoldAdd { get; set; }

        /// <summary>
        /// 貢獻度百分比
        /// </summary>
        [Excel(key: "contribution_ratio", excelTitle: "contribution", sort: 17)]
        public string ContributionRatio { get; set; }

        /// <summary>
        /// 抽水
        /// </summary>
        [Excel(key: "rake_gold", excelTitle: "rake_gold", sort: 20)]
        public decimal RakeGold { get; set; }

        /// <summary>
        /// 牌局總抽水
        /// </summary>
        [Excel(key: "round_rake_gold", excelTitle: "round_rake_gold", sort: 21)]
        public decimal RoundRakeGold { get; set; }

        /// <summary>
        /// EV 提現
        /// </summary>
        [Excel(key: "buy_ev_gold", excelTitle: "buy_ev_gold", sort: 22)]
        public decimal BuyEvGold { get; set; }
    }
}