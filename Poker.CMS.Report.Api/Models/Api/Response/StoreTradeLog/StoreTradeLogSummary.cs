using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.StoreTradeLog
{
    public class StoreTradeLogSummary
    {
        /// <summary>
        /// 獲得現金總額
        /// </summary>
        [JsonPropertyName("gold_amount")]
        public string GoldAmount { get; set; } = "0";

        /// <summary>
        /// 總代分成收益總額
        /// </summary>
        [JsonPropertyName("ga_split_gold_amount")]
        public string GaSplitGoldAmount { get; set; } = "0";

        /// <summary>
        /// 代理商分成收益總額
        /// </summary>
        [JsonPropertyName("agent_split_gold_amount")]
        public string AgentSplitGoldAmount { get; set; } = "0";
    }
}
