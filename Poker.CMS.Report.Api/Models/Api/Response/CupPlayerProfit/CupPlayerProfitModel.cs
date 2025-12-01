using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Json;
using Poker.CMS.Report.Api.Attributes;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.CupPlayerProfit
{
    public class CupPlayerProfitModel
    {
        /// <summary>
        /// 個人營收紀錄列表資料
        /// </summary>
        [JsonPropertyName("player_list")]
        public List<CupPlayerProfitListModel> CupList { get; set; }
    }
}