using System.Text.Json.Serialization;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Json;
using Poker.CMS.Report.Api.Attributes;

namespace Poker.CMS.Report.Api.Models.Api.Response.PlayerTransfer
{
    public class PlayerTransfer
    {
        /// <summary>
        /// 這筆資料的唯一識別 id
        /// </summary>
        [JsonPropertyName("id")]
        public required string Id { get; set; }

        /// <summary>
        /// 代理編號
        /// 例如 PM0100001
        /// </summary>
        [JsonPropertyName("agent_name")]
        [Excel(sort: 1)]
        [PDFColumn(name: "agent_name", sort: 0)]
        public string AgentName { get; set; }

        /// <summary>
        /// 代理名稱
        /// </summary>
        [JsonPropertyName("company_name")]
        [Excel(sort: 2)]
        [PDFColumn(name: "company_name", sort: 1)]
        public string CompanyName { get; set; }

        /// <summary>
        /// 代理商玩家編號
        /// </summary>
        [JsonPropertyName("account")]
        [Excel(sort: 3)]
        [PDFColumn(name: "account", sort: 2)]
        public string Account { get; set; }

        /// <summary>
        /// 帳戶編號
        /// </summary>
        [Excel(sort: 7)]
        [JsonPropertyName("client_uid")]
        [PDFColumn(name: "ClientUid", sort: 6)]
        public string ClientUid { get; set; }

        /// <summary>
        /// 存提時間
        /// </summary>
        [JsonPropertyName("create_time")]
        [PDFColumn(name: "create_time", sort: 10)]
        [Excel(sort: 11)]
        public string CreateTime { get; set; }

        /// <summary>
        /// 存提類型
        /// </summary>
        [JsonPropertyName("cause")]
        public GoldCause Cause { get; set; }

        /// <summary>
        /// 存提類型
        /// </summary>
        [Excel(sort: 4)]
        [JsonPropertyName("cause_name")]
        [PDFColumn(name: "cause_name", sort: 3)]
        public string CauseName { get; set; }

        /// <summary>
        /// 交易狀態 (交易成功 or 失敗)
        /// </summary>
        [JsonPropertyName("status")]
        public bool Status { get; set; }

        /// <summary>
        /// 結算狀態 (成功/失敗)
        /// </summary>
        [Excel(sort: 10)]
        [JsonPropertyName("status_name")]
        [PDFColumn(name: "status_name", sort: 9)]
        public string StatusName { get; set; }

        [JsonPropertyName("gold_type")]
        public GoldType GoldType { get; set; }

        /// <summary>
        /// 幣別
        /// </summary>
        [Excel(sort: 6)]
        [PDFColumn(name: "currency", sort: 5)]
        [JsonPropertyName("currency")]
        public string Currency { get; set; } = "USD";

        /// <summary>
        /// 存提金額
        /// </summary>
        [Excel(sort: 5)]
        [JsonPropertyName("gold_add")]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal GoldAdd { get; set; }

        /// <summary>
        /// 存提款前餘額
        /// </summary>
        [Excel(sort: 8)]
        [JsonPropertyName("gold_old")]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal GoldOld { get; set; }

        /// <summary>
        /// 存提款後餘額
        /// </summary>
        [Excel(sort: 9)]
        [JsonPropertyName("gold_new")]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal GoldNew { get; set; }
    }
}