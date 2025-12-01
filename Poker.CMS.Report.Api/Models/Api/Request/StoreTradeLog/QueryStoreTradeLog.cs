using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Request.StoreTradeLog
{
    public class QueryStoreTradeLog : QueryBase
    {
        /// <summary>
        /// 其他查詢 只能查代理編號、優勢帳號暱稱、玩家編號、商品編號、商品名稱
        /// </summary>
        [FromQuery(Name = "search")]
        [JsonPropertyName("search")]
        public string? Search { get; set; }

        /// <summary>
        /// 總代理商 id
        /// </summary>
        [FromQuery(Name = "ga_id")]
        [JsonPropertyName("ga_id")]
        public int? GaId { get; set; }

        /// <summary>
        /// 代理商 id
        /// </summary>
        [FromQuery(Name = "agent_id")]
        [JsonPropertyName("agent_id")]
        public int? AgentId { get; set; }

    }
}
