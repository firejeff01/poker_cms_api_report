using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("deposit_log")]
    public class DepositLog : IDbModel
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("pk")]
        public long Pk { get; set; }

        /// <summary>
        /// 總代理 id
        /// </summary>
        [BsonElement("ga_id")]
        public int GaId { get; set; }

        [BsonElement("agent_id")]
        public int AgentId { get; set; }

        [BsonElement("cause")]
        public int Cause { get; set; }

        [BsonElement("uid")]
        public long Uid { get; set; }

        [BsonElement("client_uid")]
        public long? ClientUid { get; set; }

        [BsonElement("account")]
        public string? Account { get; set; }

        [BsonElement("round_id")]
        public string RoundId { get; set; }

        [BsonElement("old_deposit")]
        public long OldDeposit { get; set; }

        [BsonElement("add_deposit")]
        public long AddDeposit { get; set; }

        [BsonElement("new_deposit")]
        public long NewDeposit { get; set; }

        [BsonElement("create_time")]
        public DateTime CreateTime { get; set; }
    }
}