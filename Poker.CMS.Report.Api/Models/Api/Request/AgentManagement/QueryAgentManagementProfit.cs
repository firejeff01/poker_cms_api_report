using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Request.AgentManagement
{
    public class QueryAgentManagementProfit : QueryBase, IQueryProfit
    {
        /// <summary>
        /// 其他查詢 只能 牌局編號
        /// </summary>
        [FromQuery(Name = "search")]
        [JsonPropertyName("search")]
        public string? Search { get; set; }

        /// <summary>
        /// 是否為遊戲商報表
        /// </summary>
        [FromQuery(Name = "isGameReport")]
        [JsonPropertyName("isGameReport")]
        public bool IsGameReport { get; set; } = false;
    }
}
