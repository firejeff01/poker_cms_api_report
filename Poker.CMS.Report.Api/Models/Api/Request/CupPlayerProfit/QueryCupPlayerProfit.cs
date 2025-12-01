using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Enums;
using System.Text.Json.Serialization;
using static Google.Protobuf.Reflection.FieldOptions.Types;

namespace Poker.CMS.Report.Api.Models.Api.Request.CupPlayerProfit
{
    public class QueryCupPlayerProfit : QueryBase
    {
        /// <summary>
        /// 賽事編號
        /// </summary>
        [FromQuery(Name = "cup_rule_id")]
        [JsonPropertyName("cup_rule_id")]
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
        /// 其他查詢 代理商名稱, 錦標賽名稱
        /// </summary>
        [FromQuery(Name = "search")]
        [JsonPropertyName("search")]
        public string? Search { get; set; }
    }
}