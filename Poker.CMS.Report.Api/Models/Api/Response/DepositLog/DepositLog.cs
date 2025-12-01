using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Json;
using Poker.CMS.Report.Api.Attributes;
using Poker.CMS.Report.Domain.Attributes;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.DepositLog
{
    public class DepositLog
    {
        /// <summary>
        /// 這筆資料的唯一識別 id
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// 代理編號
        /// </summary>
        [JsonPropertyName("agent_name")]
        [PDFColumn(name: "AgentName", sort: 0)]
        [Excel(sort: 1)]
        [Sort("agent_id")]
        public string AgentName { get; set; }

        /// <summary>
        /// 代理名稱
        /// </summary>
        [JsonPropertyName("company_name")]
        [PDFColumn(name: "CompanyName", sort: 1)]
        [Excel(sort: 2)]
        public string CompanyName { get; set; }

        /// <summary>
        /// 帳戶編號
        /// </summary>
        [JsonPropertyName("client_uid")]
        [PDFColumn(name: "ClientUid", sort: 2)]
        [Excel(sort: 3)]
        public string ClientUid { get; set; }

        /// <summary>
        /// 代理商玩家帳號
        /// </summary>
        [JsonPropertyName("account")]
        [PDFColumn(name: "account", sort: 3)]
        [Excel(sort: 4)]
        public string Account { get; set; }

        /// <summary>
        /// 金流異動原因
        /// </summary>
        [JsonPropertyName("cause_text")]
        [PDFColumn(name: "Gold Change Reason", sort: 4)]
        [Excel(key:"gold_cause", sort: 5)]
        [Sort("cause")]
        public string CauseText { get; set; }

        /// <summary>
        /// 異動前保證金
        /// </summary>
        [JsonPropertyName("old_deposit")]
        [PDFColumn(name: "Old Deposit", sort: 5)]
        [Excel(sort: 6)]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal OldDeposit { get; set; }

        /// <summary>
        /// 異動金額
        /// </summary>
        [JsonPropertyName("add_deposit")]
        [PDFColumn(name: "Add Deposit", sort: 6)]
        [Excel(sort: 7)]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal AddDeposit { get; set; }

        /// <summary>
        /// 異動後保證金
        /// </summary>
        [JsonPropertyName("new_deposit")]
        [PDFColumn(name: "New Deposit", sort: 7)]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        [Excel(sort: 8)]
        public decimal NewDeposit { get; set; }

        /// <summary>
        /// 相關局號 (不一定會有資料)
        /// </summary>
        [JsonPropertyName("round_id")]
        [PDFColumn(name: "related_round_id", sort: 8)]
        [Excel(key: "related_round_id", sort: 9)]
        public string RoundId { get; set; }

        /// <summary>
        /// 異動時間
        /// </summary>
        [JsonPropertyName("create_time")]
        [PDFColumn(name: "Change Time", sort: 8)]
        [Excel(key: "change_time", sort: 10)]
        public string CreateTime { get; set; }
    }
}