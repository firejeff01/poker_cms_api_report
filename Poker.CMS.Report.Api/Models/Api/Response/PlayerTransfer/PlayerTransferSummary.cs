using System.Text.Json.Serialization;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Api.Models.Api.Response.PlayerTransfer
{
    public class AgentTransferSummary
    {
        /// <summary>
        /// 總存款金額
        /// </summary>
        [JsonPropertyName("deposit")]
        public string Deposit { get; set; } = "0.0000";

        /// <summary>
        /// 上一個日/周/月的總存款金額
        /// </summary>
        [JsonPropertyName("deposit_previous")]
        public string DepositPrevious { get; set; } = "0.0000";

        /// <summary>
        /// 上一個日/周/月的總存款金額變化 正的表示增加、負的表示減少(以百分比呈現)
        /// </summary>
        [JsonPropertyName("deposit_increase")]
        public string DepositIncrease { get; set; } = "0.00%";

        /// <summary>
        /// 總存款金額的變化趨勢
        /// </summary>
        [JsonPropertyName("deposit_trend")]
        public DataTrend DepositTrend { get; set; }

        /// <summary>
        /// 總提款金額
        /// </summary>
        [JsonPropertyName("withdrawal")]
        public string Withdrawal { get; set; } = "0.0000";

        /// <summary>
        /// 上一個日/周/月的總提款金額
        /// </summary>
        [JsonPropertyName("withdrawal_previous")]
        public string WithdrawalPrevious { get; set; } = "0.0000";

        /// <summary>
        /// 上一個日/周/月的總提款金額變化 正的表示增加、負的表示減少(以百分比呈現)
        /// </summary>
        [JsonPropertyName("withdrawal_increase")]
        public string WithdrawalIncrease { get; set; } = "0.00%";

        /// <summary>
        /// 總存款金額的變化趨勢
        /// </summary>
        [JsonPropertyName("withdrawal_trend")]
        public DataTrend WithdrawalTrend { get; set; }

        /// <summary>
        /// 總存款次數
        /// </summary>
        [JsonPropertyName("deposit_count")]
        public int DepositCount { get; set; } = 0;

        /// <summary>
        /// 上一個日/周/月的總存款次數
        /// </summary>
        [JsonPropertyName("deposit_count_previous")]
        public int DepositCountPrevious { get; set; } = 0;

        /// <summary>
        /// 上一個日/周/月的總存款次數變化 正的表示增加、負的表示減少(以百分比呈現)
        /// </summary>
        [JsonPropertyName("deposit_count_increase")]
        public string DepositCountIncrease { get; set; } = "0.00%";

        /// <summary>
        /// 總存款金額的變化趨勢
        /// </summary>
        [JsonPropertyName("deposit_count_trend")]
        public DataTrend DepositCountTrend { get; set; }

        /// <summary>
        /// 總提款次數
        /// </summary>
        [JsonPropertyName("withdrawal_count")]
        public int WithdrawalCount { get; set; } = 0;

        /// <summary>
        /// 上一個日/周/月的總提款次數
        /// </summary>
        [JsonPropertyName("withdrawal_count_previous")]
        public int WithdrawalCountPrevious { get; set; } = 0;

        /// <summary>
        /// 上一個日/周/月的總提款次數變化 正的表示增加、負的表示減少(以百分比呈現)
        /// </summary>
        [JsonPropertyName("withdrawal_count_increase")]
        public string WithdrawalCountIncrease { get; set; } = "0.00%";

        /// <summary>
        /// 總存款金額的變化趨勢
        /// </summary>
        [JsonPropertyName("withdrawal_count_trend")]
        public DataTrend WithdrawalCountTrend { get; set; }
    }
}