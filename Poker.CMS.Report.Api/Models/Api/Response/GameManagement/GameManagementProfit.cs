using Poker.CMS.Common.Json;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.GameManagement
{
    public class GameManagementProfit: BaseProfitResponse
    {
        /// <summary>
        /// 遊戲商收益
        /// </summary>
        [JsonPropertyName("game_split_gold")]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal GameSplitGold { get; set; }

        /// <summary>
        /// 遊戲商分成比例
        /// </summary>
        [JsonPropertyName("game_split")]
        public string GameSplit { get; set; }

        /// <summary>
        /// 總代理收益
        /// </summary>
        [JsonPropertyName("ga_split_gold")]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal GaSplitGold { get; set; }

        /// <summary>
        /// 總代理分成比例
        /// </summary>
        [JsonPropertyName("ga_split")]
        public string GaSplit { get; set; }


        /// <summary>
        /// 房主分成比例
        /// </summary>
        [JsonPropertyName("master_split")]
        public string MasterSplit { get; set; }

        /// <summary>
        /// 房主分成金額
        /// </summary>
        [JsonPropertyName("master_split_gold")]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal MasterSplitGold { get; set; }

        /// <summary>
        /// 扣減房主後的抽水金額
        /// </summary>
        [JsonPropertyName("rake_gold_excluding_host_share")]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal RakeGoldExcludingHostShare { get; set; }
    }
}
