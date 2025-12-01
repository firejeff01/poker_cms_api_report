using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("host_profit_log_summary")]
    public class HostProfitLogSummary : ISummaryDbModel
    {
        [BsonElement("_id")]
        public string Id { get; set; }

        [BsonElement("date_mode")]
        public string DateMode { get; set; }

        [BsonElement("start_datetime")]
        public DateTime StartDateTime { get; set; }

        [BsonElement("end_datetime")]
        public DateTime EndDateTime { get; set; }

        [BsonElement("update_time")]
        public DateTime UpdateTime { get; set; }

        [BsonElement("ga_id")]
        public int? GaId { get; set; }

        [BsonElement("agent_id")]
        public int? AgentId { get; set; }

        [BsonElement("rake_gold")]
        public long RakeGold { get; set; }

        [BsonElement("commission")]
        public long Commission { get; set; }

        [BsonElement("withdrawal")]
        public long Withdrawal { get; set; }
    }
}
