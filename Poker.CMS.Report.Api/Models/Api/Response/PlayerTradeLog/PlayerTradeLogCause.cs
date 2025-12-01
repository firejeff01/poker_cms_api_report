using Poker.CMS.Common.Enums;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.PlayerTradeLog
{
    /// <summary>
    /// 玩家交易類別選單
    /// </summary>
    public class PlayerTradeLogCause
    {
        /// <summary>
        /// 金流異動原因代碼
        /// </summary>
        [JsonPropertyName("cause")]
        public GoldCause Cause { get; set; }

        /// <summary>
        /// 金流異動原因文字
        /// </summary>
        [JsonPropertyName("cause_text")]
        public string CauseText { get; set; }
    }
}
