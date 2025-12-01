using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.AgentProfit
{
    public class AgentProfitResponseForAgent : BaseResponse
    {
        /// <summary>
        /// 查詢結果
        /// </summary>
        [JsonPropertyName("data")]
        public List<AgentProfitForAgent> Data { get; set; } = new List<AgentProfitForAgent>();

        /// <summary>
        /// 查詢結果的資料總筆數
        /// </summary>
        [JsonPropertyName("recordsTotal")]
        public int RecordsTotal { get; set; }
    }
}
