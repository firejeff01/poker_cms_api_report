using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Report.Api.Models.Api.Response.AgentManagement;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Request.AgentManagement
{
    public class QueryAgentManagementEvCashExcel : AgentManagementEvCash, IQueryExcel
    {
        /// <summary>
        /// Excel 要匯出的欄位，會依照順序匯出 excel 表頭, 例如 "ga_name, ga_company_name..."
        /// </summary>
        [FromQuery(Name = "excel_title")]
        [JsonPropertyName("excel_title")]
        public string? ExcelTitle { get; set; }

        /// <summary>
        /// Excel 要匯出的資料 id , 例如 6715290f874f105acce7b348, 6715290f874f105acce7b349
        /// </summary>
        [FromQuery(Name = "excel_id")]
        [JsonPropertyName("excel_id")]
        public string? ExcelId { get; set; }
    }
}
