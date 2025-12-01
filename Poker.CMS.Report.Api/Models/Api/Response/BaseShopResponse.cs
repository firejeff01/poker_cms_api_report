using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response
{
    public class BaseShopResponse
    {
        /// <summary>
        /// 訂單號碼
        /// </summary>
        [JsonPropertyName("order_id")]
        public string OrderId { get; set; }

        /// <summary>
        /// 代理編號
        /// </summary>
        [JsonPropertyName("agent_name")]
        public string AgentName { get; set; }

        /// <summary>
        /// 代理商玩家編號
        /// </summary>
        [JsonPropertyName("account")]
        public string? Account { get; set; }

        /// <summary>
        /// 帳戶暱稱
        /// </summary>
        [JsonPropertyName("nickname")]
        public string? Nickname { get; set; }

        /// <summary>
        /// 商品編號
        /// </summary>
        [JsonPropertyName("product_id")]
        public string ProductId { get; set; }

        /// <summary>
        /// 商品名稱
        /// </summary>
        [JsonPropertyName("product_name")]
        public string ProductName { get; set; }

        /// <summary>
        /// 售價
        /// </summary>
        [JsonPropertyName("gold")]
        public string Gold { get; set; }

        /// <summary>
        /// 資料建立時間
        /// </summary>
        [JsonPropertyName("create_time")]
        public string CreateTime { get; set; }
    }
}
