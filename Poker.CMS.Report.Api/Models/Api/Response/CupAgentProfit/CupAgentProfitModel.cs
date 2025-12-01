using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Json;
using Poker.CMS.Report.Api.Attributes;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.CupAgentProfit
{
    public class CupAgentProfitModel
    {
        /// <summary>
        /// 總玩家
        /// </summary>
        [JsonPropertyName("total_player")]
        public int TotalPlayer { get; set; }

        /// <summary>
        /// 總買入次數
        /// </summary>
        [JsonPropertyName("total_buyIn")]
        public int TotalBuyIn { get; set; }

        /// <summary>
        /// 總買入
        /// </summary>
        [JsonPropertyName("total_gold")]
        public string TotalGold { get; set; }

        /// <summary>
        /// 總獎金
        /// </summary>
        [JsonPropertyName("total_bonus")]
        public string TotalBonus { get; set; }

        /// <summary>
        /// 總保底
        /// </summary>
        [JsonPropertyName("total_min_bonus")]
        public string TotalMinBonus { get; set; }

        /// <summary>
        /// 代理總收益
        /// </summary>
        [JsonPropertyName("total_agent_income")]
        public string TotalAgentIncome { get; set; }

        /// <summary>
        /// 代理總支出
        /// </summary>
        [JsonPropertyName("total_agent_payout")]
        public string TotalAgentPayout { get; set; }

        /// <summary>
        /// 代理總實收
        /// </summary>
        [JsonPropertyName("total_agent_actual_income")]
        public string TotalAgentActualIncome { get; set; }

        /// <summary>
        /// 遊戲商總收益
        /// </summary>
        [JsonPropertyName("total_game_dev_income")]
        public string TotalGameDevIncome { get; set; }

        /// <summary>
        /// 賽事營收紀錄列表資料
        /// </summary>
        [JsonPropertyName("cup_list")]
        public List<CupAgentProfitListModel> CupList { get; set; }
    }
}