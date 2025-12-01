using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.HostProfitLog
{
    public class HostProfitLogSummary
    {
        /// <summary>
        /// 總分成金額
        /// </summary>
        [JsonPropertyName("commission")]
        public string Commission { get; set; } = "0";

        /// <summary>
        /// 總提領金額
        /// </summary>
        [JsonPropertyName("withdrawal")]
        public string Withdrawal { get; set; } = "0";
    }
}
