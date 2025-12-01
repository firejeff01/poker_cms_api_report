using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Enums;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Request.OperationLog
{
    public class Query : QueryBase
    {
        /// <summary>
        /// 功能
        /// </summary>
        [FromQuery(Name = "module")]
        [JsonPropertyName("module")]
        public string? Module { get; set; }

        /// <summary>
        /// 動作 選項請參考 OperationLogAction enum
        /// </summary>
        [FromQuery(Name = "action")]
        [JsonPropertyName("action")]
        public OperationLogAction? Action { get; set; }

        /// <summary>
        /// 操作者帳號
        /// </summary>
        [FromQuery(Name = "create_user_name")]
        [JsonPropertyName("create_user_name")]
        public string? CreateUserName { get; set; }

    }
}
