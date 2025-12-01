using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Request.PlayerProfitRanking
{
    public class QueryPlayerProfitRankingExcel : QueryPlayerProfitRanking, IQueryExcel
    {
        /// <summary>
        /// Excel 要匯出的欄位，會依照順序匯出 excel 表頭
        /// </summary>
        [FromQuery(Name = "excel_title")]
        [JsonPropertyName("excel_title")]
        public string? ExcelTitle { get; set; }

        /// <summary>
        /// Excel 要匯出的資料 id
        /// </summary>
        [FromQuery(Name = "excel_id")]
        [JsonPropertyName("excel_id")]
        public string? ExcelId { get; set; }
    }
}
