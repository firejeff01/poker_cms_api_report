using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Request.EVCashoutLog
{
    public class QueryEVCashoutLog : QueryBase
    {
        /// <summary>
        /// 其他查詢 只能查帳戶編號、代理編號、代理商玩家編號、帳戶暱稱、牌局編號
        /// </summary>
        [FromQuery(Name = "search")]
        [JsonPropertyName("search")]
        public string? Search { get; set; }
    }
}