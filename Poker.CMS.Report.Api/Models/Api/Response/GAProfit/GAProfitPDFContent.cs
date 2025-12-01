using System.Text.Json.Serialization;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Api.Attributes;

namespace Poker.CMS.Report.Api.Models.Api.Response.GAProfit
{
    public class GAProfitPDFContent
    {
        /// <summary>
        /// 總代理編號
        /// 例如 PM01
        /// </summary>
        [PDFColumn(name: "GaName", sort: 0)]
        [Excel(key: "ga_name", excelTitle: "ga_name")]
        [JsonPropertyName("ga_name")]
        public string GaName { get; set; }

        /// <summary>
        /// 總代理公司名稱
        /// 例如 PokerMarsGA
        /// </summary>
        [PDFColumn(name: "GaCompanyName", sort: 1)]
        [Excel(key: "ga_company_name", excelTitle: "ga_company_name")]
        [JsonPropertyName("ga_company_name")]
        public string GaCompanyName { get; set; }

        /// <summary>
        /// 代理編號
        /// 例如 PM0100001
        /// </summary>
        [PDFColumn(name: "AgentName", sort: 2)]
        [Excel(key: "agent_name", excelTitle: "agent_name")]
        [JsonPropertyName("agent_name")]
        public string AgentName { get; set; }

        /// <summary>
        /// 代理名稱
        /// </summary>
        [PDFColumn(name: "CompanyName", sort: 3)]
        [Excel(key: "company_name", excelTitle: "company_name")]
        [JsonPropertyName("company_name")]
        public string CompanyName { get; set; }

        /// <summary>
        /// 收益/支出類型
        /// </summary>
        [PDFColumn(name: "IncomeType", sort: 4)]
        [Excel(key: "income_type", excelTitle: "income_type")]
        [JsonPropertyName("income_type")]
        public string IncomeType { get; set; }

        /// <summary>
        /// 牌局編號
        /// </summary>
        [PDFColumn(name: "RoundId", sort: 5)]
        [Excel(key: "round_id", excelTitle: "round_id")]
        [JsonPropertyName("round_id")]
        public string RoundId { get; set; }

        /// <summary>
        /// 代理商玩家編號 (只有EV反現才有這個資料，遊戲抽成是"--")
        /// </summary>
        [PDFColumn(name: "account", sort: 6)]
        [Excel(key: "account", excelTitle: "account")]
        [JsonPropertyName("account")]
        public string Account { get; set; }

        /// <summary>
        /// 分成前收益
        /// </summary>
        [PDFColumn(name: "IncomeGold", sort: 7)]
        [JsonPropertyName("income_gold")]
        public virtual string IncomeGold { get; set; }

        /// <summary>
        /// 代理商分成前收益
        /// </summary>
        [JsonPropertyName("split_gold")]
        public virtual string SplitGold { get; set; }

        /// <summary>
        /// 總代理分成比例
        /// </summary>
        [PDFColumn(name: "GA Split", sort: 8)]
        [Excel(key: "ga_split", excelTitle: "ga_split")]
        [JsonPropertyName("ga_split")]
        public string GASplit { get; set; }

        /// <summary>
        /// 代理分成比例
        /// </summary>
        [PDFColumn(name: "agent_income_split", sort: 9)]
        [Excel(key: "income_split", excelTitle: "income_split")]
        [JsonPropertyName("income_split")]
        public string IncomeSplit { get; set; }

        /// <summary>
        /// 總代理收益
        /// </summary>
        [PDFColumn(name: "ga_split_gold", sort: 10)]
        [JsonPropertyName("ga_split_gold")]
        public virtual string GASplitGold { get; set; }

        /// <summary>
        /// GA支出金額
        /// </summary>
        [PDFColumn(name: "ga_split_gold_del", sort: 11)]
        [JsonPropertyName("ga_split_gold_del")]
        public virtual string GASplitGoldDel { get; set; }

        /// <summary>
        /// 代理收益
        /// </summary>
        [PDFColumn(name: "agent_split_gold", sort: 12)]
        [JsonPropertyName("agent_split_gold")]
        public virtual string AgentSplitGold { get; set; }

        /// <summary>
        /// 代理支出
        /// </summary>
        [PDFColumn(name: "agent_split_gold_del", sort: 13)]
        [JsonPropertyName("agent_split_gold_del")]
        public virtual string AgentSplitGoldDel { get; set; }

        /// <summary>
        /// 貨幣類別
        /// </summary>
        [PDFColumn(name: "GoldType", sort: 40)]
        [Excel(key: "gold_type", excelTitle: "gold_type")]
        public string GoldTypeString { get; set; }

        /// <summary>
        /// 牌局所屬 eg. 公海牌局/全押棄牌長牌/公共桌
        /// </summary>
        [PDFColumn(name: "round_belong", sort: 50)]
        [Excel(key: "round_belong", excelTitle: "round_belong")]
        public string RoundBelong { get; set; }

        /// <summary>
        /// 結算狀態
        /// </summary>
        [PDFColumn(name: "settlement_status", sort: 60)]
        [Excel(key: "settlement_status_name", excelTitle: "settlement_status_name")]
        public string SettlementStatusName { get; set; }

        /// <summary>
        /// 交易時間
        /// </summary>
        [PDFColumn(name: "transaction_time", sort: 70)]
        [Excel(key: "transaction_time", excelTitle: "create_time")]
        [JsonPropertyName("create_time")]
        public string CreateTime { get; set; }
    }
}