using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Request.HostProfitLog
{
    public class QueryHostProfitLogForAgent : QueryBase
    {
        /// <summary>
        /// 異動原因
        /// </summary>
        [FromQuery(Name = "cause")]
        [JsonPropertyName("cause")]
        public int? Cause { get; set; }

        /// <summary>
        /// 其他查詢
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

        /// <summary>
        /// 語系參數,例如 zh-TW, 預設繁體中文
        /// </summary>
        [FromQuery(Name = "lang")]
        [JsonPropertyName("lang")]
        public string Lang { get; set; } = "zh-TW";
    }
}
