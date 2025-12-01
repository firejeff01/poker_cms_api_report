using System.Text.Json.Serialization;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Api.Models.Api.Response.DepositLog
{
    public class DepositLogSummary
    {
        /// <summary>
        /// 異動保證金
        /// </summary>
        [JsonPropertyName("add_deposit")]
        public string AddDeposit { get; set; } = "0.0000";

        /// <summary>
        /// 上一個日/周/月的異動保證金
        /// </summary>
        [JsonPropertyName("add_deposit_previous")]
        public string AddDepositPrevious { get; set; } = "0.0000";

        /// <summary>
        /// 異動保證金的變化 正的表示增加、負的表示減少(以百分比呈現)
        /// </summary>
        [JsonPropertyName("add_deposit_increase")]
        public string AddDepositIncrease { get; set; } = "0.00%";

        /// <summary>
        /// 異動保證金的變化的變化趨勢
        /// </summary>
        [JsonPropertyName("add_deposit_trend")]
        public DataTrend AddDepositTrend { get; set; }
    }
}