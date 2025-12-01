using Poker.CMS.Report.Api.Models.Api.Response.CupAgentProfit;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.CupAgentProfit
{
    /// <summary>
    /// 賽事盈虧紀錄 Api Response
    /// </summary>
    public class CupAgentProfitResponse : BaseResponse
    {
        /// <summary>
        /// 資料總數
        /// </summary>
        [JsonPropertyName("records_total")]
        public int RecordTotal { get; set; }

        /// <summary>
        /// 賽事盈虧資料
        /// </summary>
        [JsonPropertyName("data")]
        public CupAgentProfitModel Data { get; set; }
    }

}