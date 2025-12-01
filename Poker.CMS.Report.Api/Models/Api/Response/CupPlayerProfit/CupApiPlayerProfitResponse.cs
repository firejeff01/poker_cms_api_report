using Poker.CMS.Report.Api.Models.Api.Response.CupPlayerProfit;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.CupPlayerProfit
{
    /// <summary>
    /// 賽事盈虧紀錄 Agent Api
    /// </summary>
    public class CupApiPlayerProfitResponse : BaseResponse
    {
        /// <summary>
        /// 資料總數
        /// </summary>
        [JsonPropertyName("Total_count")]
        public int RecordTotal { get; set; }

        /// <summary>
        /// 個人盈虧資料
        /// </summary>
        [JsonPropertyName("Data")]
        public List<CupApiPlayerProfitListModel> Data { get; set; }
    }

}