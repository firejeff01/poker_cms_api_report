using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Request.GameManagement
{
    public class QueryGameManagementEvCash : QueryBase, IQueryEvCash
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
        /// 其他查詢 只能查 總代理編號、總代理名稱、代理編號、代理名稱、代理商玩家編號、牌局編號
        /// </summary>
        [FromQuery(Name = "search")]
        [JsonPropertyName("search")]
        public string? Search { get; set; }
    }
}
