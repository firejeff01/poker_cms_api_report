using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.HostProfitLog
{
    public class HostProfitLogForAgent
    {
        /// <summary>
        /// 遊戲類型:1: NLH 2:6+ 3:PLO 4: AoF-NLH 5: AoF-PLO
        /// </summary>
        [JsonPropertyName("Server_id")]
        public int ServerId { get; set; }

        /// <summary>
        /// 房主的帳號(-1表示沒有房主)
        /// </summary>
        [JsonPropertyName("Account")]
        public string Account { get; set; }

        /// <summary>
        /// 暱稱
        /// </summary>
        [JsonPropertyName("Nickname")]
        public string Nickname { get; set; }

        /// <summary>
        /// 局號
        /// </summary>
        [JsonPropertyName("Round_id")]
        public string RoundId { get; set; }

        /// <summary>
        /// 桌號
        /// </summary>
        [JsonPropertyName("Table_id")]
        public long? TableId { get; set; }

        /// <summary>
        /// 拆帳比例
        /// </summary>
        [JsonPropertyName("Rake")]
        public long? Rake { get; set; }

        /// <summary>
        /// 拆帳金額 >0 為拆帳金額 , 提款紀錄時 為 負數
        /// </summary>
        [JsonPropertyName("Amounts")]
        public long Amounts { get; set; }

        /// <summary>
        /// 金流異動原因 39: 抽成 40:提領
        /// </summary>
        [JsonPropertyName("Cause")]
        public int Cause { get; set; }

        /// <summary>
        /// 創建時間
        /// </summary>
        [JsonPropertyName("Create_time")]
        public long CreateTime { get; set; }
    }
}
