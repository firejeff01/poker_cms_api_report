using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.RoundSeatLogDetail
{
    /// <summary>
    /// 牌局明細主要資料
    /// </summary>
    public class Main
    {
        /// <summary>
        /// 牌局 id
        /// </summary>
        public required string RoundId { get; set; }

        /// <summary>
        /// 牌桌號
        /// </summary>
        public required long TableId { get; set; }

        /// <summary>
        /// 牌局開始時間
        /// </summary>
        public required string RoundStartTime { get; set; }

        /// <summary>
        /// 牌局結束時間
        /// </summary>
        public required string RoundEndTime { get; set; }

        /// <summary>
        /// 牌局所屬 公海 / 私海
        /// </summary>
        public required string SeaTypeName { get; set; }

        /// <summary>
        /// 玩法翻譯名
        /// </summary>
        public required string GameTypeName { get; set; }

        /// <summary>
        /// 玩法
        /// </summary>
        public required string GameType { get; set; }

        /// <summary>
        /// 全押/蓋牌
        /// </summary>
        [JsonPropertyName("AF_name")]
        public required string AFName { get; set; }

        /// <summary>
        /// 公牌1
        /// </summary>
        [JsonPropertyName("board_card_0")]
        public required string BoardCard0 { get; set; }

        /// <summary>
        /// 公牌2
        /// </summary>
        [JsonPropertyName("board_card_1")]
        public required string BoardCard1 { get; set; }

        /// <summary>
        /// 公牌3
        /// </summary>
        [JsonPropertyName("board_card_2")]
        public required string BoardCard2 { get; set; }

        /// <summary>
        /// 抽水比例
        /// </summary>
        public required string Rake { get; set; }

        /// <summary>
        /// 抽水費用
        /// </summary>
        public required string RakeGold { get; set; }

        /// <summary>
        /// EV返現
        /// </summary>
        public string? BuyEvGold { get; set; }

        /// <summary>
        /// 遊戲流程 (只有QA用的隱藏功能)
        /// </summary>
        public string ProcessDetail { get; set; } = string.Empty;

        /// <summary>
        /// 座位資料
        /// </summary>
        public IEnumerable<Seat> Seats { get; set; } = Enumerable.Empty<Seat>();

        /// <summary>
        ///  盲注/前注的玩家動作
        /// </summary>
        public Stage? Stage0 { get; set; }

        /// <summary>
        /// 翻牌前的玩家動作
        /// </summary>
        public Stage? Stage1 { get; set; }

        /// <summary>
        /// 翻牌的玩家動作
        /// </summary>
        public Stage? Stage2 { get; set; }

        /// <summary>
        /// 轉牌的玩家動作
        /// </summary>
        public Stage? Stage3 { get; set; }

        /// <summary>
        /// 河牌的玩家動作
        /// </summary>
        public Stage? Stage4 { get; set; }

    }
}
