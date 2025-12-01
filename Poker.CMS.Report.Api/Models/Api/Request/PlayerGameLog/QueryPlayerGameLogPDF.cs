using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;

namespace Poker.CMS.Report.Api.Models.Api.Request.PlayerGameLog
{
    public class QueryPlayerGameLogPDF
    {
        /// <summary>
        /// 帳戶編號
        /// </summary>
        [FromQuery(Name = "client_uid")]
        [JsonPropertyName("client_uid")]
        public long? ClientUid { get; set; }

        /// <summary>
        /// 查詢時間區間起點
        /// </summary>
        [FromQuery(Name = "start_datetime")]
        [JsonPropertyName("start_datetime")]
        public string StartDateTime { get; set; } = DateTime.Today.ToString("yyyy-MM-dd HH:mm:ss");

        /// <summary>
        /// 查詢時間區間終點
        /// </summary>
        [FromQuery(Name = "end_datetime")]
        [JsonPropertyName("end_datetime")]
        public string EndDateTime { get; set; } = DateTime.Today.AddDays(1).AddSeconds(-1).ToString("yyyy-MM-dd HH:mm:ss");
    }
}