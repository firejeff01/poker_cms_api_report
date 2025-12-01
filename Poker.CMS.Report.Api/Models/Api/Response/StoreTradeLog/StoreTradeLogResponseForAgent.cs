using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.StoreTradeLog
{
    public class StoreTradeLogResponseForAgent : BaseResponse
    {
        /// <summary>
        /// 查詢結果
        /// </summary>
        [JsonPropertyName("data")]
        public List<StoreTradeLogForAgent> Data { get; set; } = new List<StoreTradeLogForAgent>();

        /// <summary>
        /// 查詢結果的資料總筆數
        /// </summary>
        [JsonPropertyName("recordsTotal")]
        public int RecordsTotal { get; set; }
    }
}
