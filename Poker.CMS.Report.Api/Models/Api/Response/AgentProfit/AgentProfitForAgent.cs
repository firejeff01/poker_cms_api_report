using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.AgentProfit
{
    public class AgentProfitForAgent
    {
        /// <summary>
        /// 牌局編號
        /// </summary>
        [JsonPropertyName("Round_id")]
        public string RoundId { get; set; }


        /// <summary>
        /// 遊戲類型:1: NLH 2:6+ 3:PLO 4: AoF-NLH 5: AoF-PLO
        /// </summary>
        [JsonPropertyName("Server_id")]
        public int ServerId { get; set; }

        /// <summary>
        /// 桌號
        /// </summary>
        [JsonPropertyName("Table_id")]
        public long TableId { get; set; }


        /// <summary>
        /// 1 = 美元
        /// </summary>
        [JsonPropertyName("Gold_type")]
        public int GoldType { get; set; }

        /// <summary>
        /// 1:遊戲抽成, 2:保險費收入, 3:保險賠付
        /// </summary>
        [JsonPropertyName("Revenue_type")]
        public int IncomeType { get; set; }

        /// <summary>
        /// 代理商的抽水毛額(單位0.0001)
        /// </summary>
        [JsonPropertyName("Agent_rake_gold")]
        public long IncomeGold { get; set; }

        /// <summary>
        /// 分成比例 / 代理商的分成比例(單位0.01%)
        /// </summary>
        [JsonPropertyName("Agent_split")]
        public int IncomeSplit { get; set; }

        /// <summary>
        /// (分成後)收益金額/ 代理商的分成收益(單位0.0001)
        /// </summary>
        [JsonPropertyName("agent_split_gold")]
        public long AgentSplitGold { get; set; }

        /// <summary>
        /// 資料建立時間 (UTC秒數)
        /// </summary>
        [JsonPropertyName("Create_time")]
        public long CreateTime { get; set; }

        /// <summary>
        /// 代理商玩家編號
        /// </summary>
        [JsonPropertyName("Account")]
        public string Account { get; set; }
    }
}