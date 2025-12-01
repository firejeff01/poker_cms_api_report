using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Json;
using Poker.CMS.Report.Api.Attributes;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.CupPlayerProfit
{
    public class CupApiPlayerProfitListModel
    {
        /// <summary>
        /// 賽事編號
        /// </summary>
        [JsonPropertyName("Cup_id")]
        public int CupRuleId { get; set; }
        /// <summary>
        /// 代理商名稱
        /// </summary>
        [JsonPropertyName("Agent_name")]
        public string AgentName { get; set; } = "";
        /// <summary>
        /// 玩家ID
        /// </summary>
        [JsonPropertyName("Client_uid")]
        public long Uid { get; set; }
        /// <summary>
        /// 代理商玩家編號
        /// </summary>
        [JsonPropertyName("Account")]
        public string Account { get; set; }
        /// <summary>
        /// 暱稱
        /// </summary>
        [JsonPropertyName("Client_nickname")]
        public string Nickname { get; set; }
        /// <summary>
        /// 錦標賽名稱
        /// </summary>
        [JsonPropertyName("Cup_name")]
        public string Name { get; set; }
        /// <summary>
        /// 錦標賽開始時間
        /// </summary>
        [JsonPropertyName("Start_time")]
        public long StartTime { get; set; }
        /// <summary>
        /// 錦標賽結束時間
        /// </summary>
        [JsonPropertyName("End_time")]
        public long EndTime { get; set; }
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
        public string ServerIdName { get; set; }
        /// <summary>
        /// 每桌人數
        /// </summary>
        [JsonPropertyName("Max_seat")]
        public int MaxSeat { get; set; }
        /// <summary>
        /// 買入(報名費)
        /// </summary>
        [JsonPropertyName("Register_gold")]
        public long RegisterGold { get; set; }
        /// <summary>
        /// 門票
        /// </summary>
        [JsonPropertyName("Ticket_id")]
        public int Ticket { get; set; }

        /// <summary>
        /// 買入次數
        /// </summary>
        [JsonPropertyName("Buy_time")]
        public int BuyTime { get; set; }
        /// <summary>
        /// 門票張數
        /// </summary>
        [JsonPropertyName("Ticket_num")]
        public int TicketNum { get; set; }
        /// <summary>
        /// 總買入(報名費)
        /// </summary>
        [JsonPropertyName("Buy_gold")]
        public long BuyGold { get; set; }
        /// <summary>
        /// 手牌數
        /// </summary>
        [JsonPropertyName("All_round")]
        public int AllRound { get; set; }
        /// <summary>
        /// 獎金
        /// </summary>
        [JsonPropertyName("Bonus_gold")]
        public long BonusGold { get; set; }
        /// <summary>
        /// 盈虧
        /// </summary>
        [JsonPropertyName("Profit_gold")]
        public long ProfitGold { get; set; }
    }
}