using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Json;
using Poker.CMS.Report.Api.Attributes;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.CupAgentProfit
{
    public class CupAgentProfitListModel
    {
        /// <summary>
        /// 這筆資料的唯一識別 id
        /// </summary>
        [JsonPropertyName("id")]
        public required string Id { get; set; }

        /// <summary>
        /// 賽事編號
        /// </summary>
        [JsonPropertyName("cup_rule_id")]
        public int CupRuleId { get; set; }

        /// <summary>
        /// 代理ID
        /// </summary>
        [JsonPropertyName("agent_id")]
        public int AgentId { get; set; }

        /// <summary>
        /// 代理名稱
        /// </summary>
        [JsonPropertyName("agent_name")]
        public string AgentIdName { get; set; }

        /// <summary>
        /// 錦標賽上線時間
        /// </summary>
        [JsonPropertyName("start_time")]
        public string StartTime { get; set; }

        /// <summary>
        /// 錦標賽結束時間
        /// </summary>
        [JsonPropertyName("end_time")]
        public string EndTime { get; set; }

        /// <summary>
        /// 狀態
        /// </summary>
        [JsonPropertyName("status")]
        public string Status { get; set; }

        /// <summary>
        /// 錦標賽名稱
        /// </summary>
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// 賽事類別
        /// </summary>
        [JsonPropertyName("type")]
        public int Type { get; set; }

        /// <summary>
        /// 賽事類別名稱
        /// </summary>
        [JsonPropertyName("type_name")]
        public string TypeName { get; set; }

        /// <summary>
        /// 玩法
        /// </summary>
        [JsonPropertyName("server_id")]
        public int ServerId { get; set; }

        /// <summary>
        /// 玩法名稱
        /// </summary>
        [JsonPropertyName("server_name")]
        public string ServerName { get; set; }

        /// <summary>
        /// 桌人數
        /// </summary>
        [JsonPropertyName("max_seat")]
        public int MaxSeat { get; set; }

        /// <summary>
        /// 破保狀態, true: 破保, false: 未破保
        /// </summary>
        [JsonPropertyName("unbroken_flag")]
        public bool UnbrokenFlag { get; set; }

        /// <summary>
        /// 破保字串, 對應破保狀態, true: 破保, false: 未破保
        /// </summary>
        [JsonPropertyName("unbroken")]
        public string Unbroken { get; set; }

        /// <summary>
        /// 報名費
        /// </summary>
        [JsonPropertyName("register_gold")]
        public string RegisterGold { get; set; }

        /// <summary>
        /// 玩家數
        /// </summary>
        [JsonPropertyName("join_ppl")]
        public int JoinPpl { get; set; }

        /// <summary>
        /// 總玩家
        /// </summary>
        [JsonPropertyName("all_player")]
        public int AllPlayer { get; set; }

        /// <summary>
        /// 買入次數
        /// </summary>
        [JsonPropertyName("buy_in_ppl")]
        public int BuyInPpl { get; set; }

        /// <summary>
        /// 總買入次數
        /// </summary>
        [JsonPropertyName("total_buy_in_ppl")]
        public int TotalBuyInPpl { get; set; }

        /// <summary>
        /// 重複買入
        /// </summary>
        [JsonPropertyName("rebuy_in_ppl")]
        public int RebuyInPpl { get; set; }

        /// <summary>
        /// 貢獻度
        /// </summary>
        [JsonPropertyName("contribution")]
        public string Contribution { get; set; }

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
        /// 總獎金實收
        /// </summary>
        [JsonPropertyName("total_actual_bonus")]
        public string TotalActualBonus { get; set; }

        /// <summary>
        /// 保底
        /// </summary>
        [JsonPropertyName("min_bonus")]
        public string MinBonus { get; set; }

        /// <summary>
        /// 獎金池比例
        /// </summary>
        [JsonPropertyName("prize_pool_rake")]
        public string PrizePoolRake { get; set; }

        /// <summary>
        /// 代理抽水比例
        /// </summary>
        [JsonPropertyName("rake")]
        public string Rake { get; set; }

        /// <summary>
        /// 盤口費比例
        /// </summary>
        [JsonPropertyName("rake_rake")]
        public string RakeRake { get; set; }

        [JsonPropertyName("rake_rake_amount")]
        public string RakeRakeAmount { get; set; }

        /// <summary>
        /// 促銷費比例
        /// </summary>
        [JsonPropertyName("bonus_rake")]
        public string BonusRake { get; set; }

        /// <summary>
        /// 促銷費
        /// </summary>
        [JsonPropertyName("bonus_amount")]
        public string BonusAmount { get; set; }

        /// <summary>
        /// 服務費
        /// </summary>
        [JsonPropertyName("service_amount")]
        public string ServiceAmount { get; set; }
        /// <summary>
        /// 可分配獎金
        /// </summary>
        [JsonPropertyName("distributable_bonus")]
        public string DistributableBonus { get; set; }
        /// <summary>
        /// 報名費總買入金額分配
        /// </summary>
        [JsonPropertyName("allocation_total_purchase_amount")]
        public string AllocationTotalPurchaseAmount { get; set; }

        /// <summary>
        /// 遊戲商分成比例
        /// </summary>
        [JsonPropertyName("game_gold_split")]
        public string GameGoldSplit { get; set; }

        /// <summary>
        /// 遊戲商分成收益
        /// </summary>
        [JsonPropertyName("game_dev_income")]
        public string GameDevIncome { get; set; }

        /// <summary>
        /// 總代理拆帳比例
        /// </summary>
        [JsonPropertyName("ga_gold_split")]
        public string GaGoldSplit { get; set; }

        /// <summary>
        /// 代理拆帳比例
        /// </summary>
        [JsonPropertyName("gold_split")]
        public string GoldSplit { get; set; }

        /// <summary>
        /// 總代理盈虧
        /// </summary>
        [JsonPropertyName("ga_income")]
        public string GaIncome { get; set; }

        /// <summary>
        /// 代理收益
        /// </summary>
        [JsonPropertyName("agent_income")]
        public string AgentIncome { get; set; }

        /// <summary>
        /// 代理支出
        /// </summary>
        [JsonPropertyName("agent_payout")]
        public string AgentPayout { get; set; }

        /// <summary>
        /// 代理實收
        /// </summary>
        [JsonPropertyName("agent_actual_bonus")]
        public string AgentActualBonus { get; set;}

        /// <summary>
        /// 遊戲商總收益
        /// </summary>
        [JsonPropertyName("total_game_dev_income")]
        public string TotalGameDevIncome { get; set; }
    }
}