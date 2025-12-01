using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response
{
    public class BaseResponseGeneric<TData>
    {
        /// <summary>
        /// 成功或失敗 (前端用來判斷流程是否繼續)
        /// </summary>
        [JsonPropertyName("result")]
        public bool Result { get; set; } = true;

        /// <summary>
        /// 訊息
        /// </summary>
        [JsonPropertyName("msg")]
        public string Msg { get; set; } = "Success";

        /// <summary>
        /// 內容資料
        /// </summary>
        [JsonPropertyName("data")]
        public TData? Data { get; set; }
    }
}
