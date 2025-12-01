using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Enums;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Request.PlayerBalanceLog
{
    public class QueryPlayerBalanceLog : QueryBase
    {
        /// <summary>
        /// ClientUid
        /// </summary>
        [FromQuery(Name = "client_uid")]
        [JsonPropertyName("client_uid")]
        public string ClientUid { get; set; }

        /// <summary>
        /// 金流異動原因
        /// </summary>
        [FromQuery(Name = "cause")]
        [JsonPropertyName("cause")]
        public GoldCause? GoldCause { get; set; }

        /// <summary>
        /// 貨幣類型
        /// </summary>
        [FromQuery(Name = "gold_type")]
        [JsonPropertyName("gold_type")]
        public GoldType? GoldType { get; set; }
    }
}
