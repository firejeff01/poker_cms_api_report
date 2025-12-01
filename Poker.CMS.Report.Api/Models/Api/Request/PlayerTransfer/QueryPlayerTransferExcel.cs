using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Report.Api.Models.Api.Request;

namespace Poker.CMS.Report.Api.Models.Api.Request.PlayerTransfer
{
    /// <summary>
    /// 查詢玩家上下分 Excel
    /// </summary>
    /// <seealso cref="QueryPlayerTransfer" />
    /// <seealso cref="IQueryExcel" />
    public class QueryPlayerTransferExcel : QueryPlayerTransfer, IQueryExcel
    {
        /// <summary>
        /// Excel 要匯出的欄位，會依照順序匯出 excel 表頭, 例如 "ga_name, ga_company_name..."
        /// </summary>
        [FromQuery(Name = "excel_title")]
        [JsonPropertyName("excel_title")]
        public string? ExcelTitle { get; set; }

        /// <summary>
        /// Excel 要匯出的資料 id , 例如 39585537
        /// </summary>
        [FromQuery(Name = "excel_id")]
        [JsonPropertyName("excel_id")]
        public string? ExcelId { get; set; }
    }
}