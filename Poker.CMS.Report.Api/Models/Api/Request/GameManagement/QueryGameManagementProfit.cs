using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Request.GameManagement
{
    public class QueryGameManagementProfit : QueryBase, IQueryProfit
    {
        /// <summary>
        /// 其他查詢 只能查 總代理編號、總代理名稱、代理編號、代理名稱、牌局編號
        /// </summary>
        [FromQuery(Name = "search")]
        [JsonPropertyName("search")]
        public string? Search { get; set; }

        /// <summary>
        /// 是否為遊戲商報表
        /// </summary>
        [FromQuery(Name = "isGameReport")]
        [JsonPropertyName("isGameReport")]
        public bool IsGameReport { get; set; } = true;
    }
}
