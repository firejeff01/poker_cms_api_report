using System.Text.Json.Serialization;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Api.Models.Api.Response.GAProfit
{
    /// <summary>
    /// 總代理盈虧API回傳 - 彙總
    /// </summary>
    public class GAProfitSummary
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
        /// * (分成後)收益金額
        /// </summary>
        [JsonPropertyName("GA_split_gold")]
        public string GASplitGold { get; set; } = "0.0000";

        /// <summary>
        /// * 上一個日/周/月的(分成後)收益金額
        /// </summary>
        [JsonPropertyName("GA_split_gold_previous")]
        public string GASplitGoldPrevious { get; set; } = "0.0000";

        /// <summary>
        /// * (分成後)收益金額的變化 正的表示增加、負的表示減少(以百分比呈現)
        /// </summary>
        [JsonPropertyName("GA_split_gold_increase")]
        public string GASplitGoldIncrease { get; set; } = "0.00%";

        /// <summary>
        /// (分成後)收益金額的的變化趨勢
        /// </summary>
        [JsonPropertyName("GA_split_gold_trend")]
        public DataTrend IGASplitGoldTrend { get; set; }
    }
}