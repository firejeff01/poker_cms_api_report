using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.HostProfitLog
{
    public class HostProfitLogResponseForAgent : BaseResponse
    {
        /// <summary>
        /// 查詢結果
        /// </summary>
        [JsonPropertyName("data")]
        public List<HostProfitLogForAgent> Data { get; set; } = new();

        /// <summary>
        /// 查詢結果的資料總筆數
        /// </summary>
        [JsonPropertyName("recordsTotal")]
        public int RecordsTotal { get; set; }
    }
}
