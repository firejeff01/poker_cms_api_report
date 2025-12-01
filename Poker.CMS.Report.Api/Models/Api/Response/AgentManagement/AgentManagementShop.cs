using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.AgentManagement
{
    public class AgentManagementShop: BaseShopResponse
    {
        /// <summary>
        /// 代理商分成比例
        /// </summary>
        [JsonPropertyName("agent_split")]
        public string AgentSplit { get; set; }

        /// <summary>
        /// 代理商分成收益
        /// </summary>
        [JsonPropertyName("agent_split_gold")]
        public string AgentSplitGold { get; set; }
    }
}
