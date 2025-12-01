using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("host_profit_log")]
    public class HostProfitLog : IDbModel
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("pk")]
        public long Pk { get; set; }

        [BsonElement("server_id")]
        public int ServerId { get; set; }

        [BsonElement("game_nickname")]
        public string GameNickname { get; set; }

        [BsonElement("ga_id")]
        public int GaId { get; set; }

        [BsonElement("agent_id")]
        public int AgentId { get; set; }

        [BsonElement("agent_name")]
        public string AgentName { get; set; }

        [BsonElement("uid")]
        public long Uid { get; set; }

        [BsonElement("account")]
        public string Account { get; set; }

        [BsonElement("nickname")]
        public string Nickname { get; set; }

        [BsonElement("round_id")]
        public string? RoundId { get; set; }

        [BsonElement("table_id")]
        public string? TableId { get; set; }

        [BsonElement("rake")]
        public long? Rake { get; set; }

        [BsonElement("rake_gold")]
        public long RakeGold { get; set; }

        [BsonElement("rake_amounts")]
        public long RakeAmounts { get; set; }

        [BsonElement("gold_old")]
        public long GoldOld { get; set; }

        [BsonElement("gold_new")]
        public long GoldNew { get; set; }

        [BsonElement("cause")]
        public int Cause { get; set; }

        [BsonElement("create_time")]
        public DateTime CreateTime { get; set; }
    }
}
