using Poker.CMS.Common.Json;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.AgentManagement
{
    public class AgentManagementProfit: BaseProfitResponse
    {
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
