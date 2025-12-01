using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("public_sea_tables")]
    public class PublicSeaTables
    {
        [BsonElement("_id")]
        public string Id { get; set; }

        [BsonElement("pk")]
        public long Pk { get; set; }

        [BsonElement("table_id")]
        public long TableId { get; set; }

        [BsonElement("server_id")]
        public int ServerId { get; set; }

        [BsonElement("ga_id")]
        public int GaId { get; set; }

        [BsonElement("agent_id")]
        public int AgentId { get; set; }
    }
}
