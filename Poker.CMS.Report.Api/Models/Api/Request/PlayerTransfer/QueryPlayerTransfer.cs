using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Request.PlayerTransfer
{
    /// <summary>
    /// 查詢玩家上下分
    /// </summary>
    public class QueryPlayerTransfer : QueryBase
    {
        /// <summary>
        /// 可查代理編號、代理名稱、帳戶編號、代理商玩家編號
        /// </summary>
        [FromQuery(Name = "search")]
        [JsonPropertyName("search")]
        public string? Search { get; set; }
    }
}