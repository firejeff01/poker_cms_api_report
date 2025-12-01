using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("bet_log")]
    public class BetLog : IDbModel
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("pk")]
        public long Pk { get; set; }

        [BsonElement("ga_id")]
        public int GaId { get; set; }

        [BsonElement("agent_id")]
        public int AgentId { get; set; }

        [BsonElement("client_uid")]
        public long ClientUid { get; set; }

        [BsonElement("account")]
        public string Account { get; set; }

        [BsonElement("round_id")]
        public string RoundId { get; set; }

        [BsonElement("round_end_time")]
        public DateTime RoundEndTime { get; set; }

        [BsonElement("card")]
        public string Card { get; set; }

        [BsonElement("board_card_0")]
        public string BoardCard0 { get; set; }

        [BsonElement("board_card_1")]
        public string BoardCard1 { get; set; }

        [BsonElement("board_card_2")]
        public string BoardCard2 { get; set; }

        /// <summary>
        /// 池底總額
        /// </summary>
        [BsonElement("pots_all_gold")]
        public long PotsAllGold { get; set; }

        /// <summary>
        /// 投注金額
        /// </summary>
        [BsonElement("contribution")]
        public long Contribution { get; set; }

        /// <summary>
        /// 輸贏
        /// </summary>
        [BsonElement("gold_add")]
        public long GoldAdd { get; set; }

        /// <summary>
        /// 抽水比例
        /// </summary>
        [BsonElement("rake")]
        public long Rake { get; set; }

        /// <summary>
        /// 代理商抽水分成比例
        /// </summary>
        [BsonElement("agent_split")]
        public long AgentSplit { get; set; }

        /// <summary>
        /// 抽水 (已經跟總代分成過的)
        /// </summary>
        [BsonElement("rake_gold")]
        public long RakeGold { get; set; }

        /// <summary>
        /// EV盈虧
        /// </summary>
        [BsonElement("ev_revenue")]
        public long EVRevenue { get; set; }

        /// <summary>
        /// EV分成比例
        /// </summary>
        [BsonElement("ev_split")]
        public long EVSplit { get; set; }
    }
}