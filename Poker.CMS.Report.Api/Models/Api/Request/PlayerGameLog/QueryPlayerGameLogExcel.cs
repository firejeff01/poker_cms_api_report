using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Request.PlayerGameLog
{
    public class QueryPlayerGameLogExcel : QueryPlayerGameLog, IQueryExcel
    {
        /// <summary>
        /// Excel 要匯出的欄位，會依照順序匯出 excel 表頭, 例如 "ga_name, ga_company_name..."
        /// </summary>
        [FromQuery(Name = "excel_title")]
        [JsonPropertyName("excel_title")]
        public string? ExcelTitle { get; set; }

        /// <summary>
        /// Excel 要匯出的帳戶編號 (打勾選取的 row), 例如 6967949919218, 6967950069762
        /// </summary>
        [FromQuery(Name = "excel_client_uid")]
        [JsonPropertyName("excel_client_uid")]
        public string? ExcelId { get; set; }
    }
}
