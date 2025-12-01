using Poker.CMS.Common.Json;
using Poker.CMS.Report.Api.Attributes;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.GameManagement
{
    public class GameManagementEvCash: BaseEvCashResponse
    {
        /// <summary>
        /// EV手續費
        /// </summary>
        [JsonPropertyName("ev_fee")]
        public string EvFee { get; set; }

        /// <summary>
        /// 遊戲商手續費收益
        /// </summary>
        [JsonPropertyName("ev_service_fee")]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal EvServiceFee { get; set; } = 100;

        /// <summary>
        /// 遊戲商分成比例
        /// </summary>
        [JsonPropertyName("game_split")]
        public string GameSplit { get; set; }

        /// <summary>
        /// 遊戲商分成盈虧
        /// </summary>
        [JsonPropertyName("game_split_gold")]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal GameSplitGold { get; set; }


        /// <summary>
        /// 總代理分成比例
        /// </summary>
        [JsonPropertyName("ga_split")]
        public string GaSplit { get; set; }

        /// <summary>
        /// 總代理分成盈虧
        /// </summary>
        [JsonPropertyName("ga_split_gold")]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal GaSplitGold { get; set; }

    }
}
