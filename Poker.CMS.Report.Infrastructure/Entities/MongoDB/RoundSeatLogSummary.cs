using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("round_seat_log_summary")]
    public class RoundSeatLogSummary: ISummaryDbModel
    {
        [BsonElement("id")]
        public string Id { get; set; }

        [BsonElement("date_mode")]
        public string DateMode { get; set; }

        [BsonElement("ga_id")]
        public int? GaId { get; set; }

        [BsonElement("agent_id")]
        public int? AgentId { get; set; }

        [BsonElement("start_datetime")]
        public DateTime StartDateTime { get; set; }

        [BsonElement("end_datetime")]
        public DateTime EndDateTime { get; set; }

        [BsonElement("update_time")]
        public DateTime UpdateTime { get; set; }

        [BsonElement("player_count")]
        public int PlayerCount { get; set; }

        [BsonElement("contribution")]
        public long Contribution { get; set; }

        [BsonElement("gold_add")]
        public long GoldAdd { get; set; }

        [BsonElement("rake_gold")]
        public long RakeGold { get; set; }

        [BsonElement("round_count")]
        public int RoundCount { get; set; }
    }
}