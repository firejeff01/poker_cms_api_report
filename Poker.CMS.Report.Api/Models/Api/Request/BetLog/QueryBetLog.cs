using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Request.BetLog
{
    public class QueryBetLog : QueryBase
    {
        /// <summary>
        /// 代理編號
        /// </summary>
        [FromQuery(Name = "agent_name")]
        [JsonPropertyName("agent_name")]
        public string? AgentName { get; set; }

        /// <summary>
        /// 代理商玩家編號
        /// </summary>
        [FromQuery(Name = "account")]
        [JsonPropertyName("account")]
        public string? Account { get; set; }

        /// <summary>
        /// 牌局編號
        /// </summary>
        [FromQuery(Name = "round_id")]
        [JsonPropertyName("round_id")]
        public string? RoundId { get; set; }

        /// <summary>
        /// 注單號
        /// </summary>
        [FromQuery(Name = "bet_id")]
        [JsonPropertyName("bet_id")]
        public string? BetId { get; set; }
    }
}
