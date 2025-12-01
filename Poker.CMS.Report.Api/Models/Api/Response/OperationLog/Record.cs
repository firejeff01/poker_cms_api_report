using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Api.Models.Api.Response.OperationLog
{
    public class Record
    {
        /// <summary>
        /// 這筆資料的唯一識別 id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 功能
        /// </summary>
        /// <value>
        /// The module.
        /// </value>
        public required string Module { get; set; }

        /// <summary>
        /// 功能的翻譯名稱
        /// </summary>
        /// <value>
        /// The name of the module.
        /// </value>
        public required string ModuleName { get; set; }

        /// <summary>
        /// 動作
        /// </summary>
        /// <value>
        /// The action.
        /// </value>
        public OperationLogAction Action { get; set; }

        /// <summary>
        /// 動作的翻譯名稱
        /// </summary>
        /// <value>
        /// The name of the action.
        /// </value>
        public required string ActionName { get; set; }

        /// <summary>
        /// 操作是否成功
        /// </summary>
        /// <value>
        ///   <c>true</c> if success; otherwise, <c>false</c>.
        /// </value>
        public bool Success { get; set; }

        /// <summary>
        /// api 網址
        /// </summary>
        /// <value>
        /// The request URL.
        /// </value>
        public required string RequestUrl { get; set; }

        /// <summary>
        /// api 要求內文
        /// </summary>
        /// <value>
        /// The request body.
        /// </value>
        public required string RequestBody { get; set; }

        /// <summary>
        /// api 回應內文
        /// </summary>
        /// <value>
        /// The response body.
        /// </value>
        public required string ResponseBody { get; set; }

        /// <summary>
        ///  異動前資料
        /// </summary>
        /// <value>
        /// The before data.
        /// </value>
        public required string BeforeData { get; set; } = string.Empty;

        /// <summary>
        /// 異動後資料
        /// </summary>
        /// <value>
        /// The after data.
        /// </value>
        public required string AfterData { get; set; } = string.Empty;

        /// <summary>
        /// 操作者
        /// </summary>
        /// <value>
        /// The name of the create user.
        /// </value>
        public int CreateUser { get; set; }

        /// <summary>
        /// 操作者帳號
        /// </summary>
        /// <value>
        /// The name of the create user.
        /// </value>
        public required string CreateUserName { get; set; }

        /// <summary>
        /// 操作時間
        /// </summary>
        /// <value>
        /// The create time.
        /// </value>
        public required string CreateTime { get; set; }

        /// <summary>
        /// IP
        /// </summary>
        /// <value>
        /// The ip.
        /// </value>
        public required string Ip { get; set; }
    }
}