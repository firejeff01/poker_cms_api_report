using System.Text.Json.Serialization;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Api.Models.Api.Response.AgentProfit
{
    public class AgentProfitSummary
    {
        /// <summary>
        /// 分成前收益
        /// </summary>
        [JsonPropertyName("income_gold")]
        public string IncomeGold { get; set; } = "0.0000";

        /// <summary>
        /// 上一個日/周/月的分成前收益
        /// </summary>
        [JsonPropertyName("income_gold_previous")]
        public string IncomeGoldPrevious { get; set; } = "0.0000";

        /// <summary>
        /// 分成前收益的變化 正的表示增加、負的表示減少(以百分比呈現)
        /// </summary>
        [JsonPropertyName("income_gold_increase")]
        public string IncomeGoldIncrease { get; set; } = "0.00%";

        /// <summary>
        /// 分成前收益的變化趨勢
        /// </summary>
        [JsonPropertyName("income_gold_trend")]
        public DataTrend IncomeGoldTrend { get; set; }

        /// <summary>
        /// 代理商分成前收益
        /// </summary>
        [JsonPropertyName("split_gold")]
        public string SplitGold { get; set; } = "0.0000";

        /// <summary>
        /// 上一個日/周/月的代理商分成前收益
        /// </summary>
        [JsonPropertyName("split_gold_previous")]
        public string SplitGoldPrevious { get; set; } = "0.0000";

        /// <summary>
        /// 代理商分成前收益的變化 正的表示增加、負的表示減少(以百分比呈現)
        /// </summary>
        [JsonPropertyName("split_gold_increase")]
        public string SplitGoldIncrease { get; set; } = "0.00%";

        /// <summary>
        ///代理商分成收益的變化趨勢
        /// </summary>
        [JsonPropertyName("split_gold_trend")]
        public DataTrend SplitGoldTrend { get; set; }

        /// <summary>
        /// (分成後)收益金額
        /// </summary>
        [JsonPropertyName("agent_split_gold")]
        public string AgentSplitGold { get; set; } = "0.0000";

        /// <summary>
        /// 上一個日/周/月的(分成後)收益金額
        /// </summary>
        [JsonPropertyName("agent_split_gold_previous")]
        public string AgentSplitGoldPrevious { get; set; } = "0.0000";

        /// <summary>
        /// (分成後)收益金額的變化 正的表示增加、負的表示減少(以百分比呈現)
        /// </summary>
        [JsonPropertyName("agent_split_gold_increase")]
        public string AgentSplitGoldIncrease { get; set; } = "0.00%";

        /// <summary>
        /// (分成後)收益金額的變化趨勢
        /// </summary>
        [JsonPropertyName("agent_split_gold_trend")]
        public DataTrend AgentSplitGoldTrend { get; set; }
    }
}