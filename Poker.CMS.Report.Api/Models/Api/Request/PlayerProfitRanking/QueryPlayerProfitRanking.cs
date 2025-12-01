using DocumentFormat.OpenXml.Drawing.Charts;
using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Report.Domain.DTOs.PlayerProfitRanking;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Request.PlayerProfitRanking
{
    public class QueryPlayerProfitRanking : QueryBase
    {
        /// <summary>
        /// 代理編號
        /// </summary>
        [FromQuery(Name = "type")]
        [JsonPropertyName("type")]
        public ProfitType Type { get; set; }
    }

}
