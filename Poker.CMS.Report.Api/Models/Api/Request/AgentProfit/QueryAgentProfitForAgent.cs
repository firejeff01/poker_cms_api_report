using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Request.AgentProfit
{
    public class QueryAgentProfitForAgent : QueryBase
    {
        /// <summary>
        /// game_profit     =遊戲抽成;
        /// diamond_profit  =鑽石出售分成;
        /// ev_compensation =保險賠付;
        /// ev_income       =保險費收入;
        /// mod_code_gift   =泥碼贈送;
        /// </summary>
        [FromQuery(Name = "income_type")]
        [JsonPropertyName("income_type")]
        public string? IncomeType { get; set; }

        /// <summary>
        /// 其他查詢 只能查牌局編號、代理編號、代理名稱、總代編號、總代名稱
        /// </summary>
        [FromQuery(Name = "search")]
        [JsonPropertyName("search")]
        public string? Search { get; set; }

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
        /// 語系參數,例如 zh-TW, 預設繁體中文
        /// </summary>
        [FromQuery(Name = "lang")]
        [JsonPropertyName("lang")]
        public string Lang { get; set; } = "zh-TW";
    }
}