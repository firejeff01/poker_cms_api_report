using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Enums;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Request.PlayerTradeLog
{
    public class QueryPlayerTradeLog : QueryBase
    {
        /// <summary>
        /// 總代理編號
        /// </summary>
        [FromQuery(Name = "ga_id")]
        [JsonPropertyName("ga_id")]
        public int GaId { get; set; }

        /// <summary>
        /// 代理商編號
        /// </summary>
        [FromQuery(Name = "agent_id")]
        [JsonPropertyName("agent_id")]
        public int AgentId { get; set; }

        /// <summary>
        /// 金流異動原因
        /// </summary>
        [FromQuery(Name = "cause")]
        [JsonPropertyName("cause")]
        public GoldCause? GoldCause { get; set; }

        /// <summary>
        /// 貨幣類型
        /// </summary>
        [FromQuery(Name = "gold_type")]
        [JsonPropertyName("gold_type")]
        public int? GoldType { get; set; }

        /// <summary>
        /// 其他查詢（可查詢玩家編號、玩家暱稱不支援模糊查詢）
        /// </summary>
        [FromQuery(Name = "search")]
        [JsonPropertyName("search")]
        public string? Search { get; set; }
    }
}
