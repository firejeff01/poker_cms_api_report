using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    /// <summary>
    /// 總代理、代理商單日牌局數量統計
    /// </summary>
    [CollectionName("round_count")]
    public class RoundCount
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("start_datetime")]
        public DateTime StartDateTime { get; set; }

        [BsonElement("end_datetime")]
        public DateTime EndDateTime { get; set; }

        [BsonElement("ga_id")]
        public int? GaId { get; set; }

        [BsonElement("agent_id")]
        public int? AgentId { get; set; }

        [BsonElement("count")]
        public int Count { get; set; }

        /// <summary>
        /// 更新資料時間
        /// </summary>
        [BsonElement("update_datetime")]
        public DateTime UpdateDateTime { get; set; }
    }
}
