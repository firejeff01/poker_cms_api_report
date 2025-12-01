using Poker.CMS.Common.Json;
using Poker.CMS.Report.Api.Attributes;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.ProfitLog
{
    public class ProfitLog
    {
        /// <summary>
        /// 這筆資料的唯一識別 id
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// 訂單號碼
        /// </summary>
        [JsonPropertyName("order_id")]
        [Excel(sort: 1)]
        public string OrderId { get; set; }

        /// <summary>
        /// 代理編號
        /// </summary>
        [JsonPropertyName("agent_name")]
        [Excel(sort: 2)]
        public string AgentName { get; set; }

        /// <summary>
        /// 玩家編號
        /// </summary>
        [JsonPropertyName("account")]
        [Excel(sort: 3)]
        public string Account { get; set; }

        /// <summary>
        /// 交易類型
        /// 1: 上分
        /// 2: 下分 
        /// 5: 商城消費
        /// 40: 私人房主提領
        /// </summary>
        [JsonPropertyName("cause")]
        [Excel(key: "transaction_type", sort: 4)]
        public string Cause { get; set; }

        /// <summary>
        /// 商城收益
        /// </summary>
        [JsonPropertyName("shop_revenue")]
        [Excel(sort: 5)]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal ShopRevenue { get; set; }

        /// <summary>
        /// 商城分成比例
        /// </summary>
        [JsonPropertyName("shop_split")]
        [Excel(sort: 6)]
        public string ShopSplit { get; set; }

        /// <summary>
        /// 房主提領
        /// </summary>
        [JsonPropertyName("host_withdrawal")]
        [Excel(sort: 7)]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal HostWithdrawal { get; set; }

        /// <summary>
        /// 上分
        /// </summary>
        [JsonPropertyName("deposit")]
        [Excel(sort: 8)]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal Deposit { get; set; }

        /// <summary>
        /// 下分
        /// </summary>
        [JsonPropertyName("withdrawal")]
        [Excel(sort: 9)]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal Withdrawal { get; set; }

        /// <summary>
        /// 交易時間
        /// </summary>
        [JsonPropertyName("date_time")]
        [Excel(sort: 10)]
        public string DateTime { get; set; }
    }
}
