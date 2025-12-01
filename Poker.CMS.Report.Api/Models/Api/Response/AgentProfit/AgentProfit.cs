using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Json;
using Poker.CMS.Report.Api.Attributes;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.AgentProfit
{
    public class AgentProfit
    {
        /// <summary>
        /// 這筆資料的唯一識別 id
        /// </summary>
        [JsonPropertyName("id")]
        public required string Id { get; set; }

        /// <summary>
        /// 總代理編號
        /// 例如 PM01
        /// </summary>
        [JsonPropertyName("ga_name")]
        [Excel(key: "ga_name", excelTitle: "ga_name", sort: 1)]
        public string GaName { get; set; }

        /// <summary>
        /// 總代理公司名稱
        /// 例如 PokerMarsGA
        /// </summary>
        [JsonPropertyName("ga_company_name")]
        [Excel(key: "ga_company_name", excelTitle: "ga_company_name", sort: 2)]
        public string GaCompanyName { get; set; }

        /// <summary>
        /// 代理編號
        /// 例如 PM0100001
        /// </summary>
        [JsonPropertyName("agent_name")]
        [Excel(key: "agent_name", excelTitle: "agent_name", sort: 3)]
        public string AgentName { get; set; }

        /// <summary>
        /// 代理名稱
        /// </summary>
        [JsonPropertyName("company_name")]
        [Excel(key: "company_name", excelTitle: "company_name", sort: 4)]
        public string CompanyName { get; set; }

        /// <summary>
        /// 牌局編號
        /// </summary>
        [JsonPropertyName("round_id")]
        [Excel(key: "round_id", excelTitle: "round_id", sort: 5)]
        public string RoundId { get; set; }

        /// <summary>
        /// 收益/支出類型
        /// </summary>
        [JsonPropertyName("income_type")]
        public IncomeType IncomeType { get; set; }

        /// <summary>
        /// 收益/支出類型
        /// </summary>
        [JsonPropertyName("income_type_name")]
        [Excel(key: "income_type", excelTitle: "income_type_name", sort: 9)]
        public string IncomeTypeName { get; set; }

        /// <summary>
        /// 分成前收益
        /// </summary>
        [JsonPropertyName("income_gold")]
        //[Excel(key: "income_gold", excelTitle: "income_gold")]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal IncomeGold { get; set; }

        /// <summary>
        /// 代理商分成前收益 (代理盈虧要放的分成前收益)
        /// </summary>
        [JsonPropertyName("split_gold")]
        [Excel(key: "agent_gold_before_split", excelTitle: "split_gold", sort: 7)]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal SplitGold { get; set; }

        /// <summary>
        /// 分成比例
        /// </summary>
        [JsonPropertyName("income_split")]
        [Excel(key: "income_split", excelTitle: "income_split", sort: 8)]
        public string IncomeSplit { get; set; }

        /// <summary>
        /// (分成後)收益金額
        /// </summary>
        [JsonPropertyName("agent_split_gold")]
        [Excel(key: "agent_split_gold", excelTitle: "agent_split_gold", sort: 10)]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal AgentSplitGold { get; set; }

        /// <summary>
        /// 支出金額
        /// </summary>
        [JsonPropertyName("agent_split_gold_del")]
        [Excel(key: "agent_split_gold_del", excelTitle: "agent_split_gold_del", sort: 11)]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal AgentSplitGoldDel { get; set; }

        /// <summary>
        /// 1 = 公海
        /// 0 = 私海
        /// null 表示遊戲那邊 round_log 資料異常 (強制關機)
        /// </summary>
        [JsonPropertyName("sea_type")]
        public SeaType? SeaType { get; set; }

        /// <summary>
        /// 公海牌局 / 私海牌局
        /// </summary>
        [JsonPropertyName("sea_type_name")]
        public string SeaTypeName { get; set; }

        /// <summary>
        /// 公桌
        /// 私桌
        /// null 表示遊戲那邊 round_log 資料異常 (強制關機)
        /// </summary>
        [JsonPropertyName("table_type")]
        public int? TableType { get; set; }

        [JsonPropertyName("server_id")]
        public ServerId ServerId { get; set; }

        /// <summary>
        /// 遊戲名稱
        /// 例如 德州撲克
        /// </summary>
        [JsonPropertyName("game_name")]
        public string GameName { get; set; }

        /// <summary>
        /// 遊戲名稱
        /// 例如 NLH
        /// </summary>
        [JsonPropertyName("game_nickname")]
        public string GameNickName { get; set; }

        /// <summary>
        /// 1 = 美元
        /// </summary>
        [JsonPropertyName("gold_type")]
        public GoldType GoldType { get; set; }

        /// <summary>
        /// 結算狀態
        /// </summary>
        [JsonPropertyName("settlement_status_name")]
        [Excel(key: "settlement_status", excelTitle: "settlement_status_name", sort: 14)]
        public string SettlementStatusName { get; set; }

        /// <summary>
        /// 結算狀態
        /// </summary>
        [JsonPropertyName("settlement_status")]
        public int SettlementStatus { get; set; } = 1;

        /// <summary>
        /// 交易時間
        /// </summary>
        [JsonPropertyName("create_time")]
        [Excel(key: "transaction_time", excelTitle: "create_time", sort: 15)]
        public string CreateTime { get; set; }

        /// <summary>
        /// 代理商玩家編號 (只有EV反現才有這個資料，遊戲抽成是"--")
        /// </summary>
        [JsonPropertyName("account")]
        [Excel(key: "account", excelTitle: "account", sort: 6)]
        public string Account { get; set; }

        /// <summary>
        /// Gets or sets the round belong.
        /// </summary>
        [JsonPropertyName("round_belong")]
        [Excel(key: "round_belong", excelTitle: "round_belong", sort: 13)]
        public required string RoundBelong { get; set; }

        /// <summary>
        /// 1 = 美元
        /// </summary>
        [Excel(sort: 12)]
        [JsonPropertyName("gold_type_name")]
        public string GoldTypeName { get; set; }
    }
}