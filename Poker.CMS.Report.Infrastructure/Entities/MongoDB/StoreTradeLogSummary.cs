using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("shop_earnings_summary")]
    public class StoreTradeLogSummary : ISummaryDbModel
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

        [BsonElement("gold_amount")]
        public long GoldAmount { get; set; }

        [BsonElement("ga_split_gold_amount")]
        public long GaSplitGoldAmount { get; set; }

        [BsonElement("agent_split_gold_amount")]
        public long AgentSplitGoldAmount { get; set; }
    }
}
