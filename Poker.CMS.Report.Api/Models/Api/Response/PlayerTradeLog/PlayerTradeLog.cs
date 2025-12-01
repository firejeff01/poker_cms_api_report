using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Api.Attributes;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.PlayerTradeLog
{
    /// <summary>
    /// 玩家交易記錄
    /// </summary>
    public class PlayerTradeLog
    {
        /// <summary>
        /// 這筆資料的唯一識別 id
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// 代理編號
        /// 例如 PM0100001
        /// </summary>
        [JsonPropertyName("agent_name")]
        public string AgentName { get; set; }

        /// <summary>
        /// 代理名稱
        /// </summary>
        [JsonPropertyName("company_name")]
        public string CompanyName { get; set; }

        /// <summary>
        /// 代理商玩家帳號
        /// </summary>
        [JsonPropertyName("account")]
        public string Account { get; set; }

        /// <summary>
        /// 玩家暱稱
        /// </summary>
        [JsonPropertyName("player_nickname")]
        public string PlayerNickname { get; set; }

        /// <summary>
        /// 帳戶編號
        /// </summary>
        [JsonPropertyName("client_uid")]
        public string ClientUid { get; set; }

        /// <summary>
        /// 金流異動原因的分類
        /// </summary>
        [JsonPropertyName("cause_category")]
        public string CauseCategory { get; set; }

        /// <summary>
        /// 金流異動原因
        /// </summary>
        [JsonPropertyName("cause")]
        public GoldCause GoldCause { get; set; }

        /// <summary>
        /// 金流異動原因
        /// </summary>
        [JsonPropertyName("cause_text")]
        public string CauseText { get; set; }

        /// <summary>
        /// 金幣類別
        /// </summary>
        [JsonPropertyName("gold_type")]
        public GoldType GoldType { get; set; }

        /// <summary>
        /// 貨幣類型名稱
        /// </summary>
        [JsonPropertyName("gold_type_name")]
        public string GoldTypeName { get; set; }

        /// <summary>
        /// 金額
        /// </summary>
        [JsonPropertyName("gold_add")]
        public string GoldAdd { get; set; }

        /// <summary>
        /// 初始餘額
        /// </summary>
        [JsonPropertyName("gold_old")]
        public string GoldOld { get; set; }

        /// <summary>
        /// 最終餘額
        /// </summary>
        [JsonPropertyName("gold_new")]
        public string GoldNew { get; set; }

        /// <summary>
        /// 交易時間
        /// </summary>
        [JsonPropertyName("create_time")]
        public string CreateTime { get; set; }

        /// <summary>
        /// 交易狀態 (成功 or 失敗)
        /// </summary>
        [JsonPropertyName("status")]
        public bool Status { get; set; }


        /// <summary>
        /// 交易狀態的翻譯 (成功 or 失敗)
        /// </summary>
        [JsonPropertyName("status_name")]
        public string StatusName { get; set; }
    }
}