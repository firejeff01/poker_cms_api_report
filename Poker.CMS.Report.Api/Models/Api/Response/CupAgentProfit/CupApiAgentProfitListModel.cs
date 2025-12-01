using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Json;
using Poker.CMS.Report.Api.Attributes;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.CupAgentProfit
{
    public class CupApiAgentProfitListModel
    {

        /// <summary>
        /// 賽事編號
        /// </summary>
        [JsonPropertyName("Cup_id")]
        public int CupRuleId { get; set; }

        /// <summary>
        /// 代理名稱
        /// </summary>
        [JsonPropertyName("Agent_name")]
        public string AgentIdName { get; set; }

        /// <summary>
        /// 錦標賽上線時間
        /// </summary>
        [JsonPropertyName("Start_time")]
        public long StartTime { get; set; }

        /// <summary>
        /// 錦標賽結束時間
        /// </summary>
        [JsonPropertyName("End_time")]
        public long EndTime { get; set; }

        /// <summary>
        /// 狀態
        /// </summary>
        [JsonPropertyName("Status")]
        public string Status { get; set; }

        /// <summary>
        /// 錦標賽名稱
        /// </summary>
        [JsonPropertyName("Cup_name")]
        public string Name { get; set; }

        /// <summary>
        /// 賽事類別
        /// </summary>
        [JsonPropertyName("Cup_type")]
        public int Type { get; set; }

        /// <summary>
        /// 賽事類別名稱
        /// </summary>
        [JsonPropertyName("Cup_type_name")]
        public string TypeName { get; set; }

        /// <summary>
        /// 玩法
        /// </summary>
        [JsonPropertyName("Server_id")]
        public int ServerId { get; set; }

        /// <summary>
        /// 玩法名稱
        /// </summary>
        [JsonPropertyName("Server_name")]
        public string ServerName { get; set; }

        /// <summary>
        /// 桌人數
        /// </summary>
        [JsonPropertyName("Max_seat")]
        public int MaxSeat { get; set; }

        /// <summary>
        /// 破保狀態, true: 破保, false: 未破保
        /// </summary>
        [JsonPropertyName("Is_overlay")]
        public bool UnbrokenFl { get; set; }

        /// <summary>
        /// 報名費
        /// </summary>
        [JsonPropertyName("Register_gold")]
        public long RegisterGold { get; set; }

        /// <summary>
        /// 玩家數
        /// </summary>
        [JsonPropertyName("Join_ppl")]
        public int JoinPpl { get; set; }

        /// <summary>
        /// 總玩家
        /// </summary>
        [JsonPropertyName("All_player")]
        public int AllPlayer { get; set; }

        /// <summary>
        /// 買入次數
        /// </summary>
        [JsonPropertyName("Buy_in_ppl")]
        public int BuyInPpl { get; set; }

        /// <summary>
        /// 總買入次數
        /// </summary>
        [JsonPropertyName("Total_buy_in_ppl")]
        public int TotalBuyInPpl { get; set; }

        /// <summary>
        /// 重複買入
        /// </summary>
        [JsonPropertyName("Rebuy_in_ppl")]
        public int RebuyInPpl { get; set; }

        /// <summary>
        /// 貢獻度
        /// </summary>
        [JsonPropertyName("Contribution")]
        public int Contribution { get; set; }

        /// <summary>
        /// 總買入
        /// </summary>
        [JsonPropertyName("Total_gold")]
        public long TotalGold { get; set; }

        /// <summary>
        /// 總獎金
        /// </summary>
        [JsonPropertyName("Total_bonus")]
        public long TotalBonus { get; set; }

        /// <summary>
        /// 總獎金實收
        /// </summary>
        [JsonPropertyName("Total_actual_bonus")]
        public long TotalActualBonus { get; set; }

        /// <summary>
        /// 保底
        /// </summary>
        [JsonPropertyName("Min_bonus")]
        public long MinBonus { get; set; }

        /// <summary>
        /// 獎金池比例
        /// </summary>
        [JsonPropertyName("Prize_pool_rake")]
        public int PrizePoolRake { get; set; }

        /// <summary>
        /// 代理抽水比例
        /// </summary>
        [JsonPropertyName("Rake")]
        public int Rake { get; set; }

        /// <summary>
        /// 盤口費比例
        /// </summary>
        [JsonPropertyName("Cup_service_rake")]
        public int RakeRake { get; set; }

        /// <summary>
        /// 盤口費
        /// </summary>
        [JsonPropertyName("Cup_service_fee")]
        public long RakeRakeAmount { get; set; }

        /// <summary>
        /// 促銷費比例
        /// </summary>
        [JsonPropertyName("Promo_rake")]
        public int BonusRake { get; set; }

        /// <summary>
        /// 促銷費
        /// </summary>
        [JsonPropertyName("Promo_fee")]
        public long BonusAmount { get; set; }

        /// <summary>
        /// 遊戲商分成比例
        /// </summary>
        [JsonPropertyName("Game_provider_rake")]
        public int GameGoldSplit { get; set; }

        /// <summary>
        /// 遊戲商分成收益
        /// </summary>
        [JsonPropertyName("Game_provider_amount")]
        public long GameDevIncome { get; set; }

        /// <summary>
        /// 服務費
        /// </summary>
        [JsonPropertyName("Service_amount")]
        public long ServiceAmount { get; set; }
        /// <summary>
        /// 可分配獎金
        /// </summary>
        [JsonPropertyName("Distributable_bonus")]
        public long DistributableBonus { get; set; }
        /// <summary>
        /// 報名費總買入金額分配
        /// </summary>
        [JsonPropertyName("Allocation_total_purchase_amount")]
        public long AllocationTotalPurchaseAmount { get; set; }

        /// <summary>
        /// 總代理拆帳比例
        /// </summary>
        [JsonPropertyName("Master_split_rake")]
        public int MasterSplitRake { get; set; }

        /// <summary>
        /// 總代理拆帳收益
        /// </summary>
        [JsonPropertyName("Master_agent_income")]
        public long MasterAgentIncome { get; set; }

        /// <summary>
        /// 拆帳比例
        /// </summary>
        [JsonPropertyName("Gold_split")]
        public int GoldSplit { get; set; }

        /// <summary>
        /// 代理收益
        /// </summary>
        [JsonPropertyName("Agent_income")]
        public long AgentIncome { get; set; }

        /// <summary>
        /// 代理支出
        /// </summary>
        [JsonPropertyName("Agent_payout")]
        public long AgentPayout { get; set; }

        /// <summary>
        /// 代理實收
        /// </summary>
        [JsonPropertyName("Agent_actual_bonus")]
        public long AgentActualBonus { get; set;}

        [JsonPropertyName("Game_dev_income")]
        public long TotalGameDevIncome { get; set; }
    }
}