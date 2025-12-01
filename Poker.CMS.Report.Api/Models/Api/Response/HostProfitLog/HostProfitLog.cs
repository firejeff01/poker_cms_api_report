using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.HostProfitLog
{
    public class HostProfitLog
    {
        /// <summary>
        /// 桌號
        /// </summary>
        [JsonPropertyName("table_id")]
        public string TableId { get; set; }

        /// <summary>
        /// 代理編號
        /// </summary>
        [JsonPropertyName("agent_name")]
        public string AgentName { get; set; }

        /// <summary>
        /// 遊戲類型:1: NLH 2:6+ 3:PLO 4: AoF-NLH 5: AoF-PLO
        /// </summary>
        [JsonPropertyName("game_nickname")]
        public string GameNickname { get; set; }

        /// <summary>
        /// 房主的帳號(-1表示沒有房主)
        /// </summary>
        [JsonPropertyName("account")]
        public string Account { get; set; }

        /// <summary>
        /// 暱稱
        /// </summary>
        [JsonPropertyName("nickname")]
        public string Nickname { get; set; }

        /// <summary>
        /// 局號
        /// </summary>
        [JsonPropertyName("round_id")]
        public string RoundId { get; set; }

        /// <summary>
        /// 拆帳比例
        /// </summary>
        [JsonPropertyName("rake")]
        public string? Rake { get; set; }

        /// <summary>
        /// 拆帳金額 >0 為拆帳金額 , 提款紀錄時 為 負數
        /// </summary>
        [JsonPropertyName("amounts")]
        public string Amounts { get; set; }

        /// <summary>
        /// 異動前錢包餘額
        /// </summary>
        [JsonPropertyName("gold_old")]
        public string GoldOld { get; set; }

        /// <summary>
        /// 異動後錢包餘額
        /// </summary>
        [JsonPropertyName("gold_new")]
        public string GoldNew { get; set; }

        /// <summary>
        /// 異動原因 39: 抽成 40:提領
        /// </summary>
        [JsonPropertyName("cause")]
        public string Cause { get; set; }

        /// <summary>
        /// 創建時間
        /// </summary>
        [JsonPropertyName("create_time")]
        public string CreateTime { get; set; }
    }
}
