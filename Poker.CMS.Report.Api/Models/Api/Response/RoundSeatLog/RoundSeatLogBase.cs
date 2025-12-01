using Poker.CMS.Report.Api.Attributes;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.RoundSeatLog
{
    public class RoundSeatLogBase
    {
        /// <summary>
        /// 代理商編號
        /// </summary>
        [JsonPropertyName("agent_name")]
        [Excel(key: "agent_name", excelTitle: "agent_name", sort: 1)]
        public required string AgentName { get; set; }

        /// <summary>
        /// 帳戶編號
        /// </summary>
        [JsonPropertyName("client_uid")]
        [Excel(key: "client_uid", excelTitle: "client_uid", sort: 2)]
        public required string ClientUid { get; set; }

        /// <summary>
        /// 帳戶暱稱
        /// </summary>
        [JsonPropertyName("nickname")]
        [Excel(key: "nickname", excelTitle: "nickname", sort: 4)]
        public required string Nickname { get; set; }

        /// <summary>
        /// 牌局編號
        /// </summary>
        [JsonPropertyName("round_id")]
        [Excel(key: "round_id", excelTitle: "round_id", sort: 6)]
        public required string RoundId { get; set; }

        /// <summary>
        /// 牌桌號
        /// </summary>
        [JsonPropertyName("table_id")]
        [Excel(key: "table_id", excelTitle: "table_id", sort: 5)]
        public int TableId { get; set; }

        /// <summary>
        /// 牌局結束時間
        /// </summary>
        [JsonPropertyName("round_end_time")]
        [Excel(key: "round_end_time", excelTitle: "round_end_time", sort: 7)]
        public required string RoundEndTime { get; set; }

        /// <summary>
        /// 1 = 公海/
        /// 0 = 私海
        /// </summary>
        [JsonPropertyName("sea_type")]
        public int SeaType { get; set; }

        /// <summary>
        /// 公海 / 私海
        /// </summary>
        [JsonPropertyName("sea_type_name")]
        public required string SeaTypeName { get; set; }

        /// <summary>
        /// 公桌 = 1
        /// 私桌 = 0
        /// </summary>
        [JsonPropertyName("table_type")]
        public int TableType { get; set; }

        /// <summary>
        /// 私人桌/ 公共桌
        /// </summary>
        [JsonPropertyName("table_type_name")]
        public required string TableTypeName { get; set; }

        /// <summary>
        /// 玩法 名稱
        /// </summary>
        [JsonPropertyName("game_type_name")]
        [Excel(key: "game_type_name", excelTitle: "game_type_name", sort: 9)]
        public required string GameTypeName { get; set; }

        /// <summary>
        /// 手牌
        /// </summary>
        [JsonPropertyName("card")]
        [Excel(key: "card", excelTitle: "card", sort: 10)]
        public required string Card { get; set; }

        /// <summary>
        /// 公牌1
        /// </summary>
        [JsonPropertyName("board_card_0")]
        [Excel(key: "board_card_0", excelTitle: "board_card_0", sort: 11)]
        public required string BoardCard0 { get; set; }

        /// <summary>
        /// 貨幣類型
        /// </summary>
        [JsonPropertyName("gold_type")]
        [Excel(key: "gold_type", excelTitle: "gold_type", sort: 18)]
        public required string GoldType { get; set; }

        /// <summary>
        /// IP
        /// </summary>
        [JsonPropertyName("ip")]
        [Excel(key: "ip", excelTitle: "ip", sort: 23)]
        public required string Ip { get; set; }

        /// <summary>
        /// 代理商玩家編號
        /// </summary>
        [JsonPropertyName("account")]
        [Excel(key: "account", excelTitle: "account", sort: 3)]
        public required string Account { get; set; }

        /// <summary>
        /// AF
        /// </summary>
        [JsonPropertyName("AF")]
        public int AF { get; set; }

        /// <summary>
        /// AF 名稱
        /// </summary>
        [JsonPropertyName("AF_name")]
        [Excel(key: "AF", excelTitle: "AF_name", sort: 12)]
        public required string AFName { get; set; }

        /// <summary>
        /// 抽水比例
        /// </summary>
        [JsonPropertyName("rake")]
        [Excel(key: "rake", excelTitle: "rake", sort: 19)]
        public required string Rake { get; set; }

        /// <summary>
        /// 例如 公海-公共桌
        /// </summary>
        [JsonPropertyName("round_belong")]
        [Excel(key: "round_belong", excelTitle: "round_belong", sort: 8)]
        public required string RoundBelong { get; set; }
    }
}