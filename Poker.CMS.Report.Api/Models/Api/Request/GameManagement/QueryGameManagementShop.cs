using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Request.GameManagement
{
    public class QueryGameManagementShop : QueryBase, IQueryShop
    {
        /// <summary>
        /// 其他查詢 只能 代理編號、 訂單號碼、 代理商玩家編號、 帳戶暱稱、商品編號、商品名稱
        /// </summary>
        [FromQuery(Name = "search")]
        [JsonPropertyName("search")]
        public string? Search { get; set; }
    }
}
