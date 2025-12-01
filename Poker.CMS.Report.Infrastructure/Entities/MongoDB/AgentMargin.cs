using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("agent_margin_list")]
    public class AgentMargin : IDbModel
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("pk")]
        public long Pk { get; set; }

        [BsonElement("ga_id")]
        public int GaId { get; set; }

        [BsonElement("margin")]
        public long Margin { get; set; }

        [BsonElement("public_sea_join")]
        public int PublicSeaJoin { get; set; }
    }
}
