using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Enums;
using System.Text.Json.Serialization;
using static Google.Protobuf.Reflection.FieldOptions.Types;

namespace Poker.CMS.Report.Api.Models.Api.Request.CupPlayerProfit
{
    public class QueryApiCupPlayerProfit : IQueryApiCupPlayerProfit
    {
        /// <summary>
        /// 代理商編號
        /// </summary>
        [FromQuery(Name = "agent_id")]
        [JsonPropertyName("agent_id")]
        public int? AgentId { get; set; }
        /// <summary>
        /// 賽事編號
        /// </summary>
        [FromQuery(Name = "cup_id")]
        [JsonPropertyName("cup_id")]
        public int? CupRuleId { get; set; }

        /// <summary>
        /// 玩法
        /// </summary>
        [FromQuery(Name = "server_id")]
        [JsonPropertyName("server_id")]
        public CupServerId? ServerId { get; set; }

        /// <summary>
        /// 賽事類型
        /// </summary>
        [FromQuery(Name = "type")]
        [JsonPropertyName("type")]
        public CupType? Type { get; set; }
        /// <summary>
        /// 查詢時間區間起點
        /// </summary>
        [FromQuery(Name = "start_datetime")]
        [JsonPropertyName("start_datetime")]
        public string StartDateTime { get; set; } = "2000-01-01 00:00:00";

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