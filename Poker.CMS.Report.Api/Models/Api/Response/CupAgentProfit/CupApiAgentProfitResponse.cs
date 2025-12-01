using Poker.CMS.Report.Api.Models.Api.Response.CupAgentProfit;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.CupAgentProfit
{
    /// <summary>
    /// 賽事盈虧紀錄 Api Response
    /// </summary>
    public class CupApiAgentProfitResponse : BaseResponse
    {
        /// <summary>
        /// 資料總數
        /// </summary>
        [JsonPropertyName("Total_count")]
        public int RecordTotal { get; set; }

        /// <summary>
        /// 賽事營收紀錄資料
        /// </summary>
        [JsonPropertyName("Data")]
        public List<CupApiAgentProfitListModel> CupList { get; set; }
    }

}