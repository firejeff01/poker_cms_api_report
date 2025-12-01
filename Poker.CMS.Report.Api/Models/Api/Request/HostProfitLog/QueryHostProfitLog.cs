using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;

namespace Poker.CMS.Report.Api.Models.Api.Request.HostProfitLog
{
    public class QueryHostProfitLog : QueryBase
    {
        /// <summary>
        /// 異動原因
        /// </summary>
        [FromQuery(Name = "cause")]
        [JsonPropertyName("cause")]
        public int? Cause { get; set; }

        /// <summary>
        /// 其他查詢 只能查遊戲類型、代理編號、房主帳號、暱稱、局號、桌號
        /// </summary>
        [FromQuery(Name = "search")]
        [JsonPropertyName("search")]
        public string? Search { get; set; }

        /// <summary>
        /// 總代理商 id
        /// 超級管理者, 管理者可看到所有資料;
        /// 總代理商, 看到自己總代理商的資料;
        /// 代理商, 看到自己代理商的資料;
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
