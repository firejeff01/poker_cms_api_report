using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    /// <summary>
    /// 玩家每日統計資料
    /// </summary>
    [CollectionName("player_game_log")]
    public class PlayerGameLog: IReportId
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("ga_id")]
        public int GaId { get; set; }

        [BsonElement("agent_id")]
        public int AgentId { get; set; }

        [BsonElement("uid")]
        public long Uid { get; set; }

        [BsonElement("client_uid")]
        public long ClientUid { get; set; }

        [BsonElement("nickname")]
        public string Nickname { get; set; }

        [BsonElement("account")]
        public string Account { get; set; }

        [BsonElement("start_datetime")]
        public DateTime StartDateTime { get; set; }

        [BsonElement("end_datetime")]
        public DateTime EndDateTime { get; set; }

        /// <summary>
        /// 更新資料時間
        /// </summary>
        [BsonElement("update_datetime")]
        public DateTime UpdateDateTime { get; set; }

        #region 統計資料欄位

        /// <summary>
        /// 抽水
        /// </summary>
        [BsonElement("rake_gold")]
        public long RakeGold { get; set; }

        /// <summary>
        /// 總盈虧
        /// </summary>
        [BsonElement("gold_add")]
        public long GoldAdd { get; set; }

        /// <summary>
        /// 區間內玩家當時的最終餘額
        /// </summary>
        [BsonElement("gold_new")]
        public long GoldNew { get; set; }

        /// <summary>
        /// 總全壓次數
        /// </summary>
        [BsonElement("AF")]
        public int AF { get; set; }

        /// <summary>
        /// 總牌局數
        /// </summary>
        [BsonElement("round_id_count")]
        public int RoundIdCount { get; set; }

        /// <summary>
        /// NLH長牌局數
        /// </summary>
        [BsonElement("server_id_1_count")]
        public int ServerId1Count { get; set; }

        /// <summary>
        /// 6+短牌局數
        /// </summary>
        [BsonElement("server_id_2_count")]
        public int ServerId2Count { get; set; }

        /// <summary>
        /// PLO短牌局數
        /// </summary>
        [BsonElement("server_id_3_count")]
        public int ServerId3Count { get; set; }

        /// <summary>
        /// AOF全押/棄牌
        /// </summary>
        [BsonElement("server_id_4_count")]
        public int ServerId4Count { get; set; }

        /// <summary>
        /// 總投注額
        /// </summary>
        [BsonElement("contribution")]
        public long Contribution { get; set; }

        /// <summary>
        /// EV提現總額
        /// </summary>
        [BsonElement("buy_ev_gold")]
        public long BuyEvGold { get; set; }

        /// <summary>
        /// EV提現次數
        /// </summary>
        [BsonElement("buy_ev_gold_count")]
        public int BuyEvGoldCount { get; set; }

        /// <summary>
        /// 代理傭金總收益(包含EV返現)
        /// </summary>

        [BsonElement("agent_split_all_gold")]
        public long AgentSplitAllGold { get; set; }

        /// <summary>
        /// 代理傭金
        /// </summary>

        [BsonElement("agent_split_gold")]
        public long AgentSplitGold { get; set; }

        #endregion 統計資料欄位
    }
}