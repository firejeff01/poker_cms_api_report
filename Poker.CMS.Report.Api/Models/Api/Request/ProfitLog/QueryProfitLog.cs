using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;

namespace Poker.CMS.Report.Api.Models.Api.Request.ProfitLog
{
    public class QueryProfitLog : QueryBase
    {
        /// <summary>
        /// 僅可搜尋訂單號碼、代理編號、玩家編號
        /// </summary>
        [FromQuery(Name = "search")]
        [JsonPropertyName("search")]
        public string? Search { get; set; }
    }
}