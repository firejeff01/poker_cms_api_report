using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.WinLossBehavior
{
    public class WinLossBehaviorResponse
    {
        /// <summary>
        /// 手牌牌型-盈虧
        /// </summary>
        [JsonPropertyName("server_hand_card_groups")]
        public List<ServerHandCardGroup> ServerHandCardGroups { get; set; } = [];

        /// <summary>
        /// 出手時間
        /// </summary>
        [JsonPropertyName("server_take_action_groups")]
        public List<ServerTakeActionGroup> ServerTakeActionGroups { get; set; } = [];

        /// <summary>
        /// 玩家資訊
        /// </summary>
        [JsonPropertyName("player_info")]
        public PlayerInfo PlayerInfo { get; set; }

        /// <summary>
        /// 牌位-盈虧
        /// </summary>
        [JsonPropertyName("server_position_profit_groups")]
        public List<ServerPosittionProfitGroup> ServerPositionProfitGroups { get; set; }
    }

    #region TakeAction

    public class ServerTakeActionGroup
    {
        [JsonPropertyName("server_id")]
        public int ServerId { get; set; }

        [JsonPropertyName("take_action_times")]
        public List<TakeActionTime> TakeActionTimes { get; set; } = [];
    }

    public class TakeActionTime
    {
        /// <summary>
        /// 秒數
        /// </summary>
        [JsonPropertyName("second")]
        public string Second { get; set; }

        /// <summary>
        /// 筆數
        /// </summary>
        /// 
        [JsonPropertyName("count")]
        public int Count { get; set; }
    }
    #endregion

    #region HandCard
    public class ServerHandCardGroup
    {

        [JsonPropertyName("server_id")]
        public int ServerId { get; set; }

        [JsonPropertyName("hand_card_profits")]
        public List<HandCardProfit> HandCardProfits { get; set; } = [];
    }

    public class HandCardProfit
    {
        /// <summary>
        /// 手牌牌型
        /// </summary>
        [JsonPropertyName("hand_card")]
        public string HandCard { get; set; }

        /// <summary>
        /// 盈虧
        /// </summary>
        [JsonPropertyName("profit")]
        public string Profit { get; set; }

        /// <summary>
        /// 是否可疑
        /// </summary>
        [JsonPropertyName("is_suspicious")]
        public bool IsSuspicious { get; set; }
    }
    #endregion

    #region PlayerInfo
    public class PlayerInfo
    {
        /// <summary>
        /// 玩家編號
        /// </summary>
        [JsonPropertyName("client_uid")]
        public long ClientUid { get; set; }

        /// <summary>
        /// 帳戶暱稱
        /// </summary>
        [JsonPropertyName("nickname")]
        public string Nickname { get; set; }

        /// <summary>
        /// 建立時間
        /// </summary>
        [JsonPropertyName("create_time")]
        public string CreateTime { get; set; }

        /// <summary>
        /// 金幣的餘額
        /// </summary>
        [JsonPropertyName("coin")]
        public string Coin { get; set; }

        /// <summary>
        /// 體驗幣的餘額
        /// </summary>
        [JsonPropertyName("ex_coin")]
        public string ExCoin { get; set; }

        /// <summary>
        /// 鑽石的餘額
        /// </summary>
        [JsonPropertyName("diamond")]
        public string Diamond { get; set; }

        /// <summary>
        /// 泥碼的餘額
        /// </summary>
        [JsonPropertyName("dead_chips")]
        public string DeadChips { get; set; }

    }
    #endregion

    #region PostitionProfit
    public class ServerPosittionProfitGroup 
    {
        [JsonPropertyName("server_id")]
        public int ServerId { get; set; }

        [JsonPropertyName("total_profit")]
        public string ToTalProfit { get; set; }

        [JsonPropertyName("total_showdown_count")]
        public int ToTalShowdownCount { get; set; }

        [JsonPropertyName("position_profits")]
        public List<PositionProfit> PositionProfits { get; set; } = [];
    }

    public class PositionProfit
    {
        [JsonPropertyName("position")]
        public int Position { get; set; }

        [JsonPropertyName("avg_profit")]
        public string AvgProfit { get; set; }

        [JsonPropertyName("showdown_count")]
        public int ShowdownCount { get; set; }
    }
    #endregion

}
