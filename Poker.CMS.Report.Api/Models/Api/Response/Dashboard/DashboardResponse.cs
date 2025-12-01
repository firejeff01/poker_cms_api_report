using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.Dashboard
{
    public class DashboardResponse : BaseResponse
    {
        /// <summary>
        /// 查詢結果
        /// </summary>
        [JsonPropertyName("data")]
        public DashboardLog Data { get; set; } = new DashboardLog();
    }
}
