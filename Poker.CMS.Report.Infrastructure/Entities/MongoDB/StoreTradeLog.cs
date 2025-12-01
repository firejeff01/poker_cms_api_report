using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("shop_earnings_old")]
    public class StoreTradeLog : IDbModel
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("pk")]
        public long Pk { get; set; }

        [BsonElement("order_id")]
        public string OrderId { get; set; }

        [BsonElement("agent_name")]
        public string AgentName { get; set; }

        [BsonElement("account")]
        public string? Account { get; set; }

        [BsonElement("nickname")]
        public string? Nickname { get; set; }

        [BsonElement("ga_id")]
        public int GaId { get; set; }

        [BsonElement("agent_id")]
        public int AgentId { get; set; }

        [BsonElement("uid")]
        public long Uid { get; set; }

        [BsonElement("product_id")]
        public string ProductId { get; set; }

        [BsonElement("product_name")]
        public string ProductName { get; set; }

        [BsonElement("gold")]
        public long Gold { get; set; }

        [BsonElement("system_split")]
        public int SystemSplit { get; set; }

        [BsonElement("system_split_gold")]
        public long SystemSplitGold { get; set; }

        [BsonElement("ga_split")]
        public int GaSplit { get; set; }

        [BsonElement("ga_split_gold")]
        public long GaSplitGold { get; set; }

        [BsonElement("agent_split")]
        public int AgentSplit { get; set; }

        [BsonElement("agent_split_gold")]
        public long AgentSplitGold { get; set; }

        [BsonElement("create_time")]
        public DateTime CreateTime { get; set; }
    }
}
