using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.HostProfitLog
{
    public class HostProfitLogSummaryForAgent : BaseResponse
    {
        /// <summary>
        /// 分成前金額
        /// </summary>
        [JsonPropertyName("Rake_gold")]
        public long? RakeGold { get; set; }

        /// <summary>
        /// 分成後總金額
        /// </summary>
        [JsonPropertyName("Amounts")]
        public long Amounts { get; set; }

        /// <summary>
        /// 提領總金額(以負數表示)
        /// </summary>
        [JsonPropertyName("Withdrawal_gold")]
        public long WithdrawalGold { get; set; }
    }
}
