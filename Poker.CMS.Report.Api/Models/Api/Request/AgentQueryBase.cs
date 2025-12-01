using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Api.Models.Api.Request
{
    public class AgentQueryBase : IAgentQueryBase
    {
        /// <summary>
        /// 代理商 id
        /// </summary>
        [FromQuery(Name = "agent_id")]
        [JsonPropertyName("agent_id")]
        public int? AgentId { get; set; }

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
        public int Start { get; set; }

        /// <summary>
        /// 分頁筆數, 預設 10
        /// </summary>
        [FromQuery(Name = "length")]
        [JsonPropertyName("length")]
        public int Length { get; set; }
    }
}
