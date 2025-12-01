using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.EVCashoutLog
{
    public class EVCashoutLogResponseForAgent : BaseResponse
    {
        /// <summary>
        /// 查詢結果
        /// </summary>
        [JsonPropertyName("data")]
        public List<EVCashoutLogForAgent> Data { get; set; } = new List<EVCashoutLogForAgent>();

        /// <summary>
        /// 查詢結果的資料總筆數
        /// </summary>
        [JsonPropertyName("recordsTotal")]
        public int RecordsTotal { get; set; }
    }
}
