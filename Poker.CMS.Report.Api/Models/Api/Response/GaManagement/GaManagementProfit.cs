using Poker.CMS.Common.Json;
using Poker.CMS.Report.Api.Attributes;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.GaManagement
{
    public class GaManagementProfit: BaseProfitResponse
    {
        /// <summary>
        /// 遊戲商收益
        /// </summary>
        [JsonPropertyName("game_split_gold")]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal GameSplitGold { get; set; }

        /// <summary>
        /// 遊戲商分成比例
        /// </summary>
        [JsonPropertyName("game_split")]
        public string GameSplit { get; set; }

        /// <summary>
        /// 總代理收益
        /// </summary>
        [JsonPropertyName("ga_split_gold")]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal GaSplitGold { get; set; }

        /// <summary>
        /// 總代理分成比例
        /// </summary>
        [JsonPropertyName("ga_split")]
        public string GaSplit { get; set; }

        /// <summary>
        /// 代理商收益
        /// </summary>
        [JsonPropertyName("agent_split_gold")]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal AgentSplitGold { get; set; }

        /// <summary>
        /// 代理商分成比例
        /// </summary>
        [JsonPropertyName("agent_split")]
        public string AgentSplit { get; set; }
    }
}
