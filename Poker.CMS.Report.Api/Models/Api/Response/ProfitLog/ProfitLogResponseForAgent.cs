using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.ProfitLog
{
    public class ProfitLogResponseForAgent : BaseResponse
    {
        /// <summary>
        /// 查詢結果
        /// </summary>
        [JsonPropertyName("data")]
        public List<ProfitLogForAgent> Data { get; set; }

        /// <summary>
        /// 查詢結果的資料總筆數
        /// </summary>
        [JsonPropertyName("recordsTotal")]
        public int RecordsTotal { get; set; }
    }
}
