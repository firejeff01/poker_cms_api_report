using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;

namespace Poker.CMS.Report.Api.Models.Api.Request.RoundSeatLog
{
    public class QueryRoundSeatLogExcel : QueryRoundSeatLog, IQueryExcel
    {
        /// <summary>
        /// Excel 要匯出的欄位，會依照順序匯出 excel 表頭, 例如 "ga_name, ga_company_name..."
        /// </summary>
        [FromQuery(Name = "excel_title")]
        [JsonPropertyName("excel_title")]
        public string? ExcelTitle { get; set; }

        /// <summary>
        /// Excel 要匯出的資料 id , 例如 67289cd8943762304c2b3845
        /// </summary>
        [FromQuery(Name = "excel_id")]
        [JsonPropertyName("excel_id")]
        public string? ExcelId { get; set; }
    }
}