using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.ProfitLog
{
    public class ProfitLogForAgent
    {
        /// <summary>
        /// 訂單號碼
        /// </summary>
        [JsonPropertyName("Order_id")]
        public string OrderId { get; set; }

        /// <summary>
        /// 玩家編號
        /// </summary>
        [JsonPropertyName("Account")]
        public string Account { get; set; }

        /// <summary>
        /// 交易類型
        /// 1: 上分
        /// 2: 下分 
        /// 5: 商城消費
        /// 40: 私人房主提領
        /// </summary>
        [JsonPropertyName("Cause")]
        public int Cause { get; set; }

        /// <summary>
        /// 商城收益
        /// </summary>
        [JsonPropertyName("Shop_revenue")]
        public long ShopRevenue { get; set; }

        /// <summary>
        /// 商城分成比例
        /// </summary>
        [JsonPropertyName("Shop_split")]
        public long ShopSplit { get; set; }

        /// <summary>
        /// 房主提領
        /// </summary>
        [JsonPropertyName("Host_withdrawal")]
        public long HostWithdrawal { get; set; }

        /// <summary>
        /// 上分
        /// </summary>
        [JsonPropertyName("Deposit")]
        public long Deposit { get; set; }

        /// <summary>
        /// 下分
        /// </summary>
        [JsonPropertyName("Withdrawal")]
        public long Withdrawal { get; set; }

        /// <summary>
        /// 交易時間
        /// </summary>
        [JsonPropertyName("Date_time")]
        public long DateTime { get; set; }
    }
}