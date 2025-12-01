using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response
{
    public class BaseReportAndSummaryResponse<TModel, TSummaryModel> : BaseResponse
    {
        /// <summary>
        /// 查詢結果
        /// </summary>
        [JsonPropertyName("data")]
        public required IEnumerable<TModel> Data { get; set; }

        /// <summary>
        /// 查詢結果的彙總
        /// </summary>
        [JsonPropertyName("summary")]
        public required TSummaryModel Summary { get; set; }

        /// <summary>
        /// 查詢結果的資料總筆數
        /// </summary>
        [JsonPropertyName("records_total")]
        public int RecordsTotal { get; set; }
    }
}