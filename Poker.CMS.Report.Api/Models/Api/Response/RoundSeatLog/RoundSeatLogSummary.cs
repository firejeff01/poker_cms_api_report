using System.Text.Json.Serialization;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Api.Models.Api.Response.RoundSeatLog
{
    public class RoundSeatLogSummary
    {
        /// <summary>
        /// 總投注額
        /// </summary>
        [JsonPropertyName("contribution")]
        public string Contribution { get; set; } = "0.0000";

        /// <summary>
        /// 總投注額的變化 正的表示增加、負的表示減少 (以百分比呈現)
        /// </summary>
        [JsonPropertyName("contribution_increase")]
        public string ContributionIncrease { get; set; } = "0.00%";

        /// <summary>
        /// 上一個日/周/月的總投注額
        /// </summary>
        [JsonPropertyName("contribution_previous")]
        public string ContributionPrevious { get; set; } = "0.0000";

        /// <summary>
        /// 總投注額的變化趨勢
        /// </summary>
        [JsonPropertyName("contribution_trend")]
        public DataTrend ContributionTrend { get; set; }

        /// <summary>
        /// 總玩家輸贏
        /// </summary>
        [JsonPropertyName("gold_add")]
        public string GoldAdd { get; set; }

        /// <summary>
        /// 總玩家輸贏的變化 正的表示增加、負的表示減少 (以百分比呈現)
        /// </summary>
        [JsonPropertyName("gold_add_increase")]
        public string GoldAddIncrease { get; set; } = "0.00%";

        /// <summary>
        /// 上一個日/周/月的總玩家輸贏
        /// </summary>
        [JsonPropertyName("gold_add_previous")]
        public string GoldAddPrevious { get; set; } = "0.0000";

        /// <summary>
        /// 總玩家輸贏的變化趨勢
        /// </summary>
        [JsonPropertyName("gold_add_trend")]
        public DataTrend GoldAddTrend { get; set; }

        /// <summary>
        /// 總玩家數
        /// </summary>
        [JsonPropertyName("player_count")]
        public int PlayerCount { get; set; } = 0;

        /// <summary>
        /// 總玩家數的變化 正的表示增加、負的表示減少(以百分比呈現)
        /// </summary>
        [JsonPropertyName("player_count_increase")]
        public string PlayerCountIncrease { get; set; } = "0.00%";

        /// <summary>
        /// 上一個日/周/月的玩家總數
        /// </summary>
        [JsonPropertyName("player_count_previous")]
        public int PlayerCountPrevious { get; set; } = 0;

        /// <summary>
        /// 總玩家數的變化趨勢
        /// </summary>
        [JsonPropertyName("player_count_trend")]
        public DataTrend PlayerCountTrend { get; set; }

        /// <summary>
        /// 總牌局數
        /// </summary>
        [JsonPropertyName("round_count")]
        public int RoundCount { get; set; } = 0;

        /// <summary>
        /// 總牌局數的變化 正的表示增加、負的表示減少 (以百分比呈現)
        /// </summary>
        [JsonPropertyName("round_count_increase")]
        public string RoundCountIncrease { get; set; }

        /// <summary>
        /// 上一個日/周/月的總牌局數
        /// </summary>
        [JsonPropertyName("round_count_previous")]
        public int RoundCountPrevious { get; set; } = 0;

        /// <summary>
        /// 總玩家數的變化趨勢
        /// </summary>
        [JsonPropertyName("round_count_trend")]
        public DataTrend RoundCountTrend { get; set; }

        /// <summary>
        /// 總抽水
        /// </summary>
        [JsonPropertyName("rake_gold")]
        public string RakeGold { get; set; } 

        /// <summary>
        /// 總抽水的變化 正的表示增加、負的表示減少 (以百分比呈現)
        /// </summary>
        [JsonPropertyName("rake_gold_increase")]
        public string RakeGoldIncrease { get; set; } = "0.00%";

        /// <summary>
        /// 上一個日/周/月的總抽水
        /// </summary>
        [JsonPropertyName("rake_gold_previous")]
        public string RakeGoldPrevious { get; set; }

        /// <summary>
        /// 總抽水的變化趨勢
        /// </summary>
        [JsonPropertyName("rake_gold_trend")]
        public DataTrend RakeGoldTrend { get; set; }
    }
}