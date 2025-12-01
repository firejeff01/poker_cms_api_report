using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.Interface;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Request
{
    /// <summary>
    /// 基本的API查詢條件
    /// </summary>
    public class QueryBase : ISortable, IReportQueryBase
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

        /// <summary>
        /// 排序欄位
        /// </summary>
        [FromQuery(Name = "sort")]
        [JsonPropertyName("sort")]
        public string? Sort { get; set; }

        /// <summary>
        /// 排序方向 0:正向, 1:反向; 預設是 0(正向排序)
        /// </summary>
        [FromQuery(Name = "sort_dir")]
        [JsonPropertyName("sort_dir")]
        public SortDir SortDir { get; set; }

        /// <summary>
        /// 分頁的起點, 預設 0
        /// </summary>
        [FromQuery(Name = "start")]
        [JsonPropertyName("start")]
        public int Start { get; set; } = 0;

        /// <summary>
        /// 分頁筆數, 預設 25
        /// </summary>
        [FromQuery(Name = "length")]
        [JsonPropertyName("length")]
        public int Length { get; set; } = 25;
    }
}
