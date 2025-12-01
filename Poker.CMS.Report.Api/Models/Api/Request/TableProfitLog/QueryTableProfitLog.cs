using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Enums;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Request.TableProfitLog
{
    public class QueryTableProfitLog : QueryBase
    {
        /// <summary>
        /// 牌桌類別: 0=私人桌，1=公共桌
        /// </summary>
        [FromQuery(Name = "is_public")]
        [JsonPropertyName("is_public")]
        public int? IsPublic { get; set; }

        /// <summary>
        /// 牌桌所屬: 0=私海，1=公海 
        /// </summary>
        [FromQuery(Name = "sea_type")]
        [JsonPropertyName("sea_type")]
        public SeaType? SeaType { get; set; }

        /// <summary>
        /// 遊戲等級
        /// </summary>
        [FromQuery(Name = "rule_lv")]
        [JsonPropertyName("rule_lv")]
        public int? RuleLv { get; set; }

        /// <summary>
        /// 玩法
        /// </summary>
        [FromQuery(Name = "server_id")]
        [JsonPropertyName("server_id")]
        public ServerId? ServerId { get; set; }

        /// <summary>
        /// 其他查詢 只能查牌桌編號、代理編號
        /// </summary>
        [FromQuery(Name = "search")]
        [JsonPropertyName("search")]
        public string? Search { get; set; }

    }
}
