using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Report.Api.Models.Api.Request;

namespace Poker.CMS.Report.Api.Models.Api.Request.DepositLog
{
    public class QueryDepositLog : QueryBase
    {
        /// <summary>
        /// 其他查詢 可查代理編號/代理名稱/玩家帳號/代理玩家編號/相關局號
        /// </summary>
        [FromQuery(Name = "search")]
        [JsonPropertyName("search")]
        public string? Search { get; set; }
    }
}