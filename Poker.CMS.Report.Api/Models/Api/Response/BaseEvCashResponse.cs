using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Json;
using Poker.CMS.Report.Api.Attributes;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response
{
    public class BaseEvCashResponse
    {
        /// <summary>
        /// 這筆資料的唯一識別 id
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; }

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
        /// </summary>
        [JsonPropertyName("agent_name")]
        public required string AgentName { get; set; }

        /// <summary>
        /// 代理名稱
        /// </summary>
        [JsonPropertyName("agent_company_name")]
        public string AgentCompanyName { get; set; }


        /// <summary>
        /// 收益/支出類型
        /// </summary>
        [JsonPropertyName("income_type")]
        public IncomeType IncomeType { get; set; }

        /// <summary>
        /// 收益/支出類型
        /// </summary>
        [JsonPropertyName("income_type_name")]
        public string IncomeTypeName { get; set; }

        /// <summary>
        /// 牌局編號
        /// </summary>
        [JsonPropertyName("round_id")]
        public required string RoundId { get; set; }

        /// <summary>
        /// 代理商玩家編號
        /// </summary>
        [JsonPropertyName("account")]
        public required string Account { get; set; }

        /// <summary>
        /// 總盈虧
        /// </summary>
        [JsonPropertyName("total_profit")]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public required decimal TotalProfit { get; set; }

        /// <summary>
        /// 1 = 美元
        /// </summary>
        [JsonPropertyName("gold_type")]
        public GoldType GoldType { get; set; }

        [JsonPropertyName("gold_type_name")]
        public string GoldTypeName { get; set; }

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
        [Excel(key: "transaction_time", excelTitle: "create_time")]
        public string CreateTime { get; set; }


    }
}
