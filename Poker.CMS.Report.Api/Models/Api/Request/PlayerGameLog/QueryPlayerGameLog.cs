using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Request.PlayerGameLog
{
    /// <summary>
    /// 玩家牌局的查詢條件
    /// </summary>
    public class QueryPlayerGameLog : QueryBase
    {
        /// <summary>
        /// 代理編號
        /// </summary>
        [FromQuery(Name = "agent_name")]
        [JsonPropertyName("agent_name")]
        public string? AgentName { get; set; }

        /// <summary>
        /// 帳戶編號
        /// </summary>
        [FromQuery(Name = "client_uid")]
        [JsonPropertyName("client_uid")]
        public long? ClientUid { get; set; }

        /// <summary>
        /// 代理商玩家編號
        /// </summary>
        [FromQuery(Name = "account")]
        [JsonPropertyName("account")]
        public string? Account { get; set; }
    }
}