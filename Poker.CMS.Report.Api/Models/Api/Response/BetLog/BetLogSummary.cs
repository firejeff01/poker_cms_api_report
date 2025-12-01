using System.Text.Json.Serialization;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Api.Models.Api.Response.BetLog
{
    public class BetLogSummary
    {
        /// <summary>
        /// EV 盈虧
        /// </summary>
        [JsonPropertyName("ev_revenue")]
        public string EvRevenue { get; set; }

        /// <summary>
        /// EV 盈虧的變化 正的表示增加、負的表示減少 (以百分比呈現)
        /// </summary>
        [JsonPropertyName("ev_revenue_increase")]
        public string EvRevenuIncrease { get; set; } = "0.00%";

        /// <summary>
        /// 上一個日/周/月的EV 盈虧
        /// </summary>
        [JsonPropertyName("ev_revenue_previous")]
        public string EvRevenuPrevious { get; set; }

        /// <summary>
        /// EV 盈虧的變化趨勢
        /// </summary>
        [JsonPropertyName("ev_revenue_trend")]
        public DataTrend EvRevenuTrend { get; set; }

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