using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Api.Models.Api.Request.WinLossBehavior
{
    /// <summary>
    /// 牌局盈虧行為查詢條件
    /// </summary>
    public class QueryProfitForPlayer : QueryBase
    {
        /// <summary>
        /// 帳戶編號
        /// </summary>
        [FromQuery(Name = "client_uid")]
        [JsonPropertyName("client_uid")]
        public long ClientUid { get; set; }
    }
}