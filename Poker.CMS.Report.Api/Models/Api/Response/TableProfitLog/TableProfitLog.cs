using Poker.CMS.Common.Attributes;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.TableProfitLog
{
    public class TableProfitLog
    {
        /// <summary>
        /// 牌桌編號
        /// </summary>
        [JsonPropertyName("table_id")]
        public long TableId { get; set; }

        /// <summary>
        /// 代理編號
        /// </summary>
        [JsonPropertyName("agent_name")]
        public string AgentName { get; set; }

        /// <summary>
        /// 玩法
        /// </summary>
        [JsonPropertyName("game_nickname")]
        public string GameNickname { get; set; }

        /// <summary>
        /// 牌桌人數
        /// </summary>
        [JsonPropertyName("max_player")]
        public int MaxPlayer { get; set; }

        /// <summary>
        /// 盲注/前注
        /// </summary>
        [JsonPropertyName("ante_gold")]
        public string AnteGold { get; set; }

        [JsonPropertyName("sb_gold")]
        public string SbGold { get; set; }

        [JsonPropertyName("bb_gold")]
        public string BbGold { get; set; }

        /// <summary>
        /// 買入注碼
        /// </summary>
        [JsonPropertyName("min_buy_gold")]
        public string MinBuyGold { get; set; }

        [JsonPropertyName("max_buy_gold")]
        public string MaxBuyGold { get; set; }

        /// <summary>
        /// 貨幣種類
        /// </summary>
        [JsonPropertyName("gold_type")]
        public int GoldType { get; set; }

        /// <summary>
        /// 遊戲等級
        /// </summary>
        [JsonPropertyName("rule_lv")]
        public int RuleLv { get; set; }

        /// <summary>
        /// 遊戲等級 翻譯名稱
        /// </summary>
        [JsonPropertyName("rule_lv_name")]
        public string RuleLvName { get; set; }

        /// <summary>
        /// 牌桌所屬: 0=私海，1=公海 
        /// </summary>
        [JsonPropertyName("sea_type")]
        public int SeaType { get; set; }

        /// <summary>
        /// 牌桌所屬: 翻譯名稱
        /// </summary>
        [JsonPropertyName("sea_type_name")]
        public string SeaTypeName { get; set; }

        /// <summary>
        /// 牌桌類別: 0=私人桌，1=公共桌
        /// </summary>
        [JsonPropertyName("is_public")]
        public int IsPublic { get; set; }

        /// <summary>
        /// 牌桌類別: 翻譯名稱
        /// </summary>
        [JsonPropertyName("table_type_name")]
        public string TableTypeName { get; set; }

        /// <summary>
        /// 建立時間
        /// </summary>
        [JsonPropertyName("create_time")]
        public string CreateTime { get; set; }

        /// <summary>
        /// 抽水比例
        /// </summary>
        [JsonPropertyName("rake")]
        public string Rake { get; set; }

        [JsonPropertyName("max_rake_gold")]
        public string MaxRakeGold { get; set; }

        /// <summary>
        /// 牌局總數
        /// </summary>
        [JsonPropertyName("round_count")]
        public int RoundCount { get; set; }

        /// <summary>
        /// 牌桌總注額
        /// </summary>
        [JsonPropertyName("pots_all_gold")]
        public string PotsAllGold { get; set; }

        /// <summary>
        /// 牌桌抽水量
        /// </summary>
        [JsonPropertyName("rake_gold")]
        public string RakeGold { get; set; }

        /// <summary>
        /// 總抽成
        /// </summary>
        [JsonPropertyName("agent_split_gold")]
        public string AgentSplitGold { get; set; }

        /// <summary>
        /// 幣別
        /// </summary>
        [JsonPropertyName("currency")]
        public string Currency { get; set; }
    }
}
