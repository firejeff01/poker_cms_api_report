using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.RoundSeatLog
{
    public class RoundSeatLogSummaryOriginal
    {
        /// <summary>
        /// 總投注額
        /// </summary>
        public long Contribution { get; set; }

        /// <summary>
        /// 總投注額的變化 正的表示增加、負的表示減少 (以百分比呈現)
        /// </summary>
        [JsonPropertyName("contribution_increase")]
        public double ContributionIncrease { get; set; } = 0;

        /// <summary>
        /// 上一個日/周/月的總投注額
        /// </summary>
        [JsonPropertyName("contribution_previous")]
        public long ContributionPrevious { get; set; }

        /// <summary>
        /// 總玩家數
        /// </summary>
        public int PlayerCount { get; set; }

        /// <summary>
        /// 總玩家數的變化 正的表示增加、負的表示減少(以百分比呈現)
        /// </summary>
        public double PlayerCountIncrease { get; set; } = 0;

        /// <summary>
        /// 上一個日/周/月的玩家總數
        /// </summary>
        public int PlayerCountPrevious { get; set; }

        /// <summary>
        /// 總牌局數
        /// </summary>
        [JsonPropertyName("round_count")]
        public int RoundCount { get; set; }

        /// <summary>
        /// 總牌局數的變化 正的表示增加、負的表示減少 (以百分比呈現)
        /// </summary>
        [JsonPropertyName("round_count_increase")]
        public double RoundCountIncrease { get; set; } = 0;

        /// <summary>
        /// 上一個日/周/月的總牌局數
        /// </summary>
        [JsonPropertyName("round_count_previous")]
        public int RoundCountPrevious { get; set; }
    }
}