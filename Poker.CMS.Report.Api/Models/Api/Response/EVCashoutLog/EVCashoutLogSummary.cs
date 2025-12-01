using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.EVCashoutLog
{
    public class EVCashoutLogSummary
    {
        /// <summary>
        /// EV返現總金額(USD) 
        /// </summary>
        [JsonPropertyName("ev_totalAmount")]
        public string EvTotalAmount { get; set; } = "0";

        /// <summary>
        /// EV總收益(USD)
        /// </summary>
        [JsonPropertyName("ev_totalBonus")]
        public string EvTotalBonus { get; set; } = "0";

        /// <summary>
        /// 總EV返現次數
        /// </summary>
        [JsonPropertyName("ev_totalCount")]
        public string EvTotalCount { get; set; } = "0";

        /// <summary>
        /// 總EV返現接受次數
        /// </summary>
        [JsonPropertyName("ev_acceptCount")]
        public string EvAcceptCount { get; set; } = "0";

        /// <summary>
        /// 總EV返現拒絕次數
        /// </summary>
        [JsonPropertyName("ev_rejectCount")]
        public string EvRejectCount { get; set; } = "0";

    }
}
