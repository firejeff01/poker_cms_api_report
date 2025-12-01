using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Json;
using Poker.CMS.Report.Api.Attributes;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response
{
    public class BaseProfitResponse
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
        public string GaName { get; set; }

        /// <summary>
        /// 總代理公司名稱
        /// 例如 PokerMarsGA
        /// </summary>
        [JsonPropertyName("ga_company_name")]
        public string GaCompanyName { get; set; }

        /// <summary>
        /// 代理編號
        /// 例如 PM0100001
        /// </summary>
        [JsonPropertyName("agent_name")]
        public string AgentName { get; set; }

        /// <summary>
        /// 代理名稱
        /// </summary>
        [JsonPropertyName("agent_company_name")]
        public string AgentCompanyName { get; set; }

        /// <summary>
        /// 牌局編號
        /// </summary>
        [JsonPropertyName("round_id")]
        public string RoundId { get; set; }

        /// <summary>
        /// 1 = 美元
        /// </summary>
        [JsonPropertyName("gold_type")]
        public GoldType GoldType { get; set; }

        [JsonPropertyName("gold_type_name")]
        public string GoldTypeName { get; set; }

        /// <summary>
        /// Gets or sets the round belong.
        /// </summary>
        [JsonPropertyName("round_belong")]
        public required string RoundBelong { get; set; }

        /// <summary>
        /// 結算狀態
        /// </summary>
        [JsonPropertyName("settlement_status_name")]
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
        public string CreateTime { get; set; }

        /// <summary>
        /// 總抽水
        /// </summary>
        [JsonPropertyName("all_rake_gold")]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal AllRakeGold { get; set; }

        /// <summary>
        /// 代理商的貢獻比例
        /// </summary>
        [BsonElement("agent_contribution_split")]
        public string AgentContributionSplit { get; set; }

        /// <summary>
        /// 抽水比例
        /// </summary>
        [JsonPropertyName("rake")]
        public string Rake { get; set; }
    }
}
