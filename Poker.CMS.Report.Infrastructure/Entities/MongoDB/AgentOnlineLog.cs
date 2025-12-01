using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("agent_online_log")]
    public class AgentOnlineLog : IDbModel
    {
        [BsonId]
        public ObjectId Id { get; set; }

        /// <summary>
        /// 來源 table 的 game_id
        /// </summary>
        [BsonElement("pk")]
        public long Pk { get; set; }

        [BsonElement("server_id")]
        public int ServerId { get; set; }

        [BsonElement("ga_id")]
        public int GaId { get; set; }

        [BsonElement("agent_id")]
        public int AgentId { get; set; }

        [BsonElement("ppl_num")]
        public int PplNum { get; set; }

        [BsonElement("play_ppl_num")]
        public int PlayPplNum { get; set; }

        [BsonElement("create_time")]
        public DateTime CreateTime { get; set; }
    }
}
