using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.RoundSeatLog
{
    public class RoundSeatLogForAgent
    {
        /// <summary>
        /// 這筆資料的唯一識別 id
        /// </summary>
        [JsonPropertyName("ID")]
        public long Id { get; set; }

        /// <summary>
        /// 牌桌號
        /// </summary>
        [JsonPropertyName("Table_id")]
        public int TableId { get; set; }

        /// <summary>
        /// 牌局編號
        /// </summary>
        [JsonPropertyName("Round_id")]
        public string RoundId { get; set; }

        /// <summary>
        /// 玩法
        /// </summary>
        [JsonPropertyName("Game_name")]
        public string GameType { get; set; }

        /// <summary>
        /// 1 = 公海/
        /// 0 = 私海
        /// </summary>
        [JsonPropertyName("Sea_type")]
        public int SeaType { get; set; }

        /// <summary>
        /// 公桌 = 1 / (舊 api 欄位是 is_public )
        /// 私桌 = 0
        /// </summary>
        [JsonPropertyName("Is_public")]
        public int TableType { get; set; }

        /// <summary>
        /// 牌局結束時間
        /// </summary>
        [JsonPropertyName("Date_time")]
        public long RoundEndTime { get; set; }

        /// <summary>
        /// 池底總額
        /// </summary>
        [JsonPropertyName("Pots")]
        public long PotsAllGold { get; set; }

        /// <summary>
        /// 代理商玩家編號
        /// </summary>
        [JsonPropertyName("Account")]
        public string Account { get; set; }

        /// <summary>
        /// 帳戶暱稱
        /// </summary>
        [JsonPropertyName("Nickname")]
        public string Nickname { get; set; }

        /// <summary>
        /// 貢獻度
        /// </summary>
        [JsonPropertyName("Bets")]
        public long Contribution { get; set; }

        /// <summary>
        /// 貢獻度百分比
        /// </summary>
        [JsonPropertyName("Contribution_ratio")]
        public long ContributionRatio1 { get; set; }

        /// <summary>
        /// 初始玩家餘額
        /// </summary>
        [JsonPropertyName("Gold_old")]
        public long GoldOld { get; set; }

        /// <summary>
        /// 玩家輸贏
        /// </summary>
        [JsonPropertyName("Gold_add")]
        public long GoldAdd { get; set; }

        /// <summary>
        /// 最終玩家餘額
        /// </summary>
        [JsonPropertyName("Gold_new")]
        public long GoldNew { get; set; }

        /// <summary>
        /// 抽水比例
        /// </summary>
        [JsonPropertyName("Rake")]
        public long Rake { get; set; }

        /// <summary>
        /// AF
        /// </summary>
        [JsonPropertyName("AF")]
        public int AF { get; set; }

        /// <summary>
        /// 手牌
        /// </summary>
        [JsonPropertyName("Hands_card")]
        public string Card { get; set; }

        /// <summary>
        /// 公牌1
        /// </summary>
        [JsonPropertyName("Board_card_0")]
        public string BoardCard0 { get; set; }

        /// <summary>
        /// 公牌2
        /// </summary>
        [JsonPropertyName("Board_card_1")]
        public string BoardCard1 { get; set; }

        /// <summary>
        /// 公牌3
        /// </summary>
        [JsonPropertyName("Board_card_2")]
        public string BoardCard2 { get; set; }

        /// <summary>
        /// 貨幣類型
        /// </summary>
        [JsonPropertyName("Gold_type")]
        public int GoldType { get; set; }

        /// <summary>
        /// EV 提現
        /// </summary>
        [JsonPropertyName("EV_cashout")]
        public long BuyEvGold { get; set; }

        /// <summary>
        /// 玩家牌局抽水
        /// </summary>
        [JsonPropertyName("Account_rake_gold")]
        public long RakeGold { get; set; }

        /// <summary>
        /// 牌局總抽水
        /// </summary>
        [JsonPropertyName("Round_rake_gold")]
        public long RoundRakeGold { get; set; }
    }
}