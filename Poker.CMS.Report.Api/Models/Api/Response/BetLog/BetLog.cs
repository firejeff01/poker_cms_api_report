using Poker.CMS.Common.Json;
using Poker.CMS.Report.Api.Attributes;
using Poker.CMS.Report.Domain.Attributes;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.BetLog
{
    public class BetLog
    {
        /// <summary>
        /// 這筆資料的唯一識別 id
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// 注單號
        /// </summary>
        [JsonPropertyName("bet_id")]
        [Excel(sort: 1)]
        public string BetId { get; set; }

        /// <summary>
        /// 代理商編號
        /// </summary>
        [JsonPropertyName("agent_name")]
        [Excel(sort: 2)]
        public string AgentName { get; set; }

        /// <summary>
        /// 玩家帳號
        /// </summary>
        [JsonPropertyName("account")]
        [Excel(sort: 3)]
        public string Account { get; set; }

        /// <summary>
        /// 牌局開始時間
        /// </summary>
        [JsonPropertyName("round_start_time")]
        [Excel(sort: 4)]
        public string RoundStartTime { get; set; }

        /// <summary>
        /// 牌局結束時間
        /// </summary>
        [JsonPropertyName("round_end_time")]
        [Excel(sort: 5)]
        public string RoundEndTime { get; set; }

        /// <summary>
        /// 牌局編號
        /// </summary>
        [JsonPropertyName("round_id")]
        [Excel(sort: 6)]
        public string RoundId { get; set; }

        /// <summary>
        /// 玩法
        /// </summary>
        [JsonPropertyName("game_type")]
        [Excel(sort: 7)]
        [Sort("game_nickname")]
        public string GameType { get; set; }

        /// <summary>
        /// 玩家輸贏
        /// </summary>
        [JsonPropertyName("gold_add")]
        [Excel(key: "player_win/loss", sort: 8)]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal GoldAdd { get; set; }

        /// <summary>
        /// 池底總額
        /// </summary>
        [JsonPropertyName("pots_all_gold")]
        [Excel(sort: 9)]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal PotsAllGold { get; set; }

        /// <summary>
        /// 下注金額
        /// </summary>
        [JsonPropertyName("bets")]
        [Excel(sort: 10)]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        [Sort("contribution")]
        public decimal Bets { get; set; }

        /// <summary>
        /// 手牌
        /// </summary>
        [JsonPropertyName("card")]
        [Excel(sort: 11)]
        public string Card { get; set; }

        /// <summary>
        /// 公牌1
        /// </summary>
        [JsonPropertyName("board_card_0")]
        [Excel(key: "board_card", excelTitle: "board_card_0", sort: 12)]
        public string BoardCard0 { get; set; }

        /// <summary>
        /// 公牌2
        /// </summary>
        [JsonPropertyName("board_card_1")]
        public string BoardCard1 { get; set; }

        /// <summary>
        /// 公牌3
        /// </summary>
        [JsonPropertyName("board_card_2")]
        public string BoardCard2 { get; set; }

        /// <summary>
        /// EV 盈虧
        /// </summary>
        [JsonPropertyName("ev_revenue")]
        [Excel(sort: 13)]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal EvRevenue { get; set; }

        /// <summary>
        /// EV 分成比例
        /// </summary>
        [JsonPropertyName("ev_split")]
        [Excel(key: "ev_split", excelTitle: "ev_split", sort: 14)]
        public string EVSplit { get; set; }

        /// <summary>
        /// 抽水(系統跟總代理分成後的金額) = 總代理所得 + 代理所得
        /// </summary>
        [JsonPropertyName("rake_gold")]
        [Excel(sort: 15)]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal RakeGold { get; set; }

        /// <summary>
        /// 玩家該局抽水分成比例
        /// </summary>
        [JsonPropertyName("rake_split")]
        [Excel(sort: 16)]
        public string RakeSplit { get; set; }

        /// <summary>
        /// 抽水比例(玩家該局抽水比例)
        /// </summary>
        [JsonPropertyName("rake")]
        [Excel(sort: 17)]
        public string Rake { get; set; }

        /// <summary>
        /// 總抽水金額(玩家該局實際被抽的總金額)
        /// </summary>
        [JsonPropertyName("rake_amount")]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        [Excel(sort: 18)]
        public decimal RakeAmount { get; set; }
    }
}