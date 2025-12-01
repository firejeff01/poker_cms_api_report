using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Api.Models.Api.Request.RoundSeatLog
{
    /// <summary>
    /// 牌局座位記錄查詢條件
    /// </summary>
    public class QueryRoundSeatLogForAgent : QueryBase
    {
        /// <summary>
        /// 總代理商 id
        /// </summary>
        [FromQuery(Name = "ga_id")]
        [JsonPropertyName("ga_id")]
        public int? GaId { get; set; }

        /// <summary>
        /// 代理商 id
        /// </summary>
        [FromQuery(Name = "agent_id")]
        [JsonPropertyName("agent_id")]
        public int? AgentId { get; set; }

        /// <summary>
        /// 代理編號
        /// </summary>
        [FromQuery(Name = "agent_name")]
        [JsonPropertyName("agent_name")]
        public string? AgentName { get; set; }

        /// <summary>
        /// 帳戶編號
        /// </summary>
        [FromQuery(Name = "client_uid")]
        [JsonPropertyName("client_uid")]
        public string? ClientUid { get; set; }

        /// <summary>
        /// 代理商玩家編號
        /// </summary>
        [FromQuery(Name = "account")]
        [JsonPropertyName("account")]
        public string? Account { get; set; }

        /// <summary>
        /// 牌局編號
        /// </summary>
        [FromQuery(Name = "round_id")]
        [JsonPropertyName("round_id")]
        public string? RoundId { get; set; }

        /// <summary>
        /// 0=私海; 1=公海
        /// </summary>
        [FromQuery(Name = "sea_type")]
        [JsonPropertyName("sea_type")]
        public SeaType? SeaType { get; set; }

        /// <summary>
        /// 遊戲玩法
        /// </summary>
        [FromQuery(Name = "server_id")]
        [JsonPropertyName("server_id")]
        public ServerId? ServerId { get; set; }

        /// <summary>
        /// 其他查詢 只能查 帳戶暱稱
        /// </summary>
        [FromQuery(Name = "search")]
        [JsonPropertyName("search")]
        public string? Search { get; set; }

        /// <summary>
        /// 語系參數,例如 zh-TW, 預設繁體中文
        /// </summary>
        [FromQuery(Name = "lang")]
        [JsonPropertyName("lang")]
        public string Lang { get; set; } = "zh-TW";
    }
}