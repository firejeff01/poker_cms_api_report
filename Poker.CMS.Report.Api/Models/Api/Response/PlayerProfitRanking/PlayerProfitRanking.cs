using Poker.CMS.Common.Json;
using Poker.CMS.Report.Api.Attributes;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.PlayerProfitRanking
{
    public class PlayerProfitRanking
    {
        /// <summary>
        /// 排名
        /// </summary>
        [JsonPropertyName("rank_number")]
        [Excel(key: "rank_number", excelTitle: "rank_number", sort: 1)]
        public int RankNumber { get; set; }

        /// <summary>
        /// Account
        /// </summary>
        [JsonPropertyName("account")]
        [Excel(key: "player_account", excelTitle: "account", sort: 2)]
        public string Account { get; set; }

        /// <summary>
        /// 創立時間
        /// </summary>
        [JsonPropertyName("start_datetime")]
        [Excel(key: "start_datetime", excelTitle: "start_datetime", sort: 3)]
        public string StartDateTime { get; set; }

        /// <summary>
        /// 盈虧數據
        /// </summary>
        [JsonPropertyName("gold_add")]
        [Excel(key: "profit_and_loss_data", excelTitle: "gold_add", sort: 4)]
        [JsonConverter(typeof(AmountStringJsonConverter))]
        public decimal GoldAdd { get; set; }

        [JsonPropertyName("gold_add_positive")]
        public bool GoldAddPositive { get; set; }
    }
}
