using Poker.CMS.Report.Api.Models.Api.Response.CupPlayerProfit;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.CupPlayerProfit
{
    /// <summary>
    /// 賽事盈虧紀錄 Api Response
    /// </summary>
    public class CupPlayerProfitResponse : BaseResponse
    {
        /// <summary>
        /// 資料總數
        /// </summary>
        [JsonPropertyName("records_total")]
        public int RecordTotal { get; set; }

        /// <summary>
        /// 個人盈虧資料
        /// </summary>
        [JsonPropertyName("data")]
        public CupPlayerProfitModel Data { get; set; }
    }

}