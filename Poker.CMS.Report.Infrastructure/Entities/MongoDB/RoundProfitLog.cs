using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("round_profit_log")]
    public class RoundProfitLog : IDbModel
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("pk")]
        public long Pk { get; set; }

        [BsonElement("table_id")]
        public long TableId { get; set; }

        [BsonElement("server_id")]
        public int ServerId { get; set; }

        [BsonElement("round_id")]
        public string RoundId { get; set; }

        [BsonElement("ga_id")]
        public int GaId { get; set; }

        [BsonElement("agent_id")]
        public int AgentId { get; set; }

        [BsonElement("agent_name")]
        public string AgentName { get; set; }

        [BsonElement("rule_id")]
        public int RuleId { get; set; }

        [BsonElement("sea_type")]
        public int SeaType { get; set; }

        [BsonElement("is_public")]
        public int IsPublic { get; set; }

        [BsonElement("rule_lv")]
        public int RuleLv { get; set; }

        [BsonElement("table_create_time")]
        public DateTime TableCreateTime { get; set; }

        [BsonElement("round_end_time")]
        public DateTime RoundEndTime { get; set; }

        [BsonElement("rake_gold")]
        public long RakeGold { get; set; }

        [BsonElement("pots_all_gold")]
        public long PotsAllGold { get; set; }

        [BsonElement("agent_split_gold")]
        public long AgentSplitGold { get; set; }
    }
}
