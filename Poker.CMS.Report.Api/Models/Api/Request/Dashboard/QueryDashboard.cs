using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;

namespace Poker.CMS.Report.Api.Models.Api.Request.Dashboard
{
    public class QueryDashboard
    {
        /// <summary>
        /// 查詢時間區間起點
        /// </summary>
        [FromQuery(Name = "start_datetime")]
        [JsonPropertyName("start_datetime")]
        public string StartDateTime { get; set; } = DateTime.Today.ToString("yyyy-MM-dd HH:mm:ss");

        /// <summary>
        /// 查詢時間區間終點
        /// </summary>
        [FromQuery(Name = "end_datetime")]
        [JsonPropertyName("end_datetime")]
        public string EndDateTime { get; set; } = DateTime.Today.AddDays(1).AddSeconds(-1).ToString("yyyy-MM-dd HH:mm:ss");

        /// <summary>
        /// 有本日 D、本周 W、本月 M 三種，如果沒有傳的話就 彙總的 昨日/上週/上個月 比較資料跟上升下降百分比 都直接回傳 0
        /// </summary>
        [FromQuery(Name = "date_mode")]
        [JsonPropertyName("date_mode")]
        public string? DateMode { get; set; }
    }
}