using Poker.CMS.Common.Json;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.AgentManagement
{
    public class AgentManagementEvCash: BaseEvCashResponse
    {
        /// <summary>
        /// 代理分成盈虧
        /// </summary>
        [JsonPropertyName("agent_split_gold")]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal AgentSplitGold { get; set; }

        /// <summary>
        /// 代理分成比例
        /// </summary>
        [JsonPropertyName("agent_split")]
        public string AgentSplit { get; set; }
    }
}
