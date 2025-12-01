using System.Text.Json.Serialization;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Json;
using Poker.CMS.Report.Api.Attributes;

namespace Poker.CMS.Report.Api.Models.Api.Response.PlayerGameLog
{
    public class PlayerGameLog
    {
        public int AgentId { get; set; }

        /// <summary>
        /// 總全壓次數
        /// </summary>
        [JsonPropertyName("AF")]
        [Excel(key: "af_name", excelTitle:"AF", sort: 6)]
        [PDFColumn(name: "af_name", sort: 5)]
        public int AF { get; set; }

        /// <summary>
        /// 代理商別名/代理編號
        /// </summary>
        [JsonPropertyName("agent_name")]
        [Excel(sort: 0)]
        [PDFColumn(name: "AgentName", sort: 0)]
        public string AgentName { get; set; }

        /// <summary>
        /// 帳戶編號
        /// </summary>
        [JsonPropertyName("client_uid")]
        [Excel(sort: 1)]
        [PDFColumn(name: "ClientUid", sort: 1)]
        public string ClientUid { get; set; }

        /// <summary>
        /// 代理商玩家編號
        /// </summary>
        [JsonPropertyName("account")]
        [Excel(sort: 2)]
        [PDFColumn(name: "account", sort: 2)]
        public string Account { get; set; }

        /// <summary>
        /// EV提現次數
        /// </summary>
        [JsonPropertyName("buy_ev_gold_count")]
        [Excel(sort: 15)]
        [PDFColumn(name: "Buy Ev Gold Count", sort: 14)]
        public int BuyEvGoldCount { get; set; }

        /// <summary>
        /// 總盈虧是否為正數
        /// </summary>
        [JsonPropertyName("gold_add_positive")]
        public bool IsGoldAddPositive { get; set; }

        /// <summary>
        /// 帳戶暱稱
        /// </summary>
        [JsonPropertyName("nickname")]
        [Excel(sort: 3)]
        [PDFColumn(name: "Nickname", sort: 3)]
        public string Nickname { get; set; }

        /// <summary>
        /// 總牌局數
        /// </summary>
        [JsonPropertyName("round_id_count")]
        [Excel(key: "round_count", excelTitle: "round_id_count", sort: 7)]
        [PDFColumn(name: "round_count", sort: 6)]
        public int RoundIdCount { get; set; }

        /// <summary>
        /// NLH長牌局數
        /// </summary>
        [JsonPropertyName("server_id_1_count")]
        [Excel(key: "nlh_name", excelTitle: "server_id_1_count", sort: 8)]
        [PDFColumn(name: "nlh_name", sort: 7)]
        public int ServerId1Count { get; set; }

        /// <summary>
        /// 6+短牌局數
        /// </summary>
        [JsonPropertyName("server_id_2_count")]
        [Excel(key:"6+_name", excelTitle: "server_id_2_count", sort: 9)]
        [PDFColumn(name: "6+_name", sort: 8)]
        public int ServerId2Count { get; set; }

        /// <summary>
        /// PLO短牌局數
        /// </summary>
        [JsonPropertyName("server_id_3_count")]
        [Excel(key: "plo_name", excelTitle: "server_id_3_count", sort: 10)]
        [PDFColumn(name: "plo_name", sort: 9)]
        public int ServerId3Count { get; set; }

        /// <summary>
        /// AOF全押/棄牌
        /// </summary>
        [JsonPropertyName("server_id_4_count")]
        [Excel(key: "aof_name", "server_id_4_count", sort: 11)]
        [PDFColumn(name: "aof_name", sort: 10)]
        public int ServerId4Count { get; set; }

        /// <summary>
        /// 玩家 id
        /// </summary>
        [JsonPropertyName("uid")]
        public long Uid { get; set; }

        /// <summary>
        /// 代理傭金
        /// </summary>
        [JsonPropertyName("agent_split_all_gold")]
        [Excel(sort: 13)]
        [PDFColumn(name: "AgentSplitAllGold", sort: 13)]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal AgentSplitAllGold { get; set; }

        /// <summary>
        /// 總抽水
        /// </summary>
        [JsonPropertyName("rake_gold")]
        [Excel(key: "total_rake_gold", sort: 14)]
        [PDFColumn(name: "total_rake_gold", sort: 15)]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal RakeGold { get; set; }

        /// <summary>
        /// EV提現總額
        /// </summary>
        [JsonPropertyName("buy_ev_gold")]
        [Excel(sort: 16)]
        [PDFColumn(name: "BuyEvGold", sort: 15)]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal BuyEvGold { get; set; }

        /// <summary>
        /// 總投注額
        /// </summary>
        [JsonPropertyName("contribution")]
        [Excel(sort: 4)]
        [PDFColumn(name: "contribution", sort: 4)]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal Contribution { get; set; }

        /// <summary>
        /// 總盈虧
        /// </summary>
        [JsonPropertyName("gold_add")]
        [Excel(key: "total_profit", sort: 5)]
        [PDFColumn(name: "total_profit", sort: 5)]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal GoldAdd { get; set; }

        /// <summary>
        /// 查詢區間內玩家當時的最終餘額
        /// </summary>
        [JsonPropertyName("gold_new")]
        [Excel(sort: 12)]
        [PDFColumn(name: "GoldNew", sort: 11)]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal GoldNew { get; set; }
    }
}