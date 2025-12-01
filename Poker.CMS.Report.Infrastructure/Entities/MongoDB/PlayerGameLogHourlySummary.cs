using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("player_game_log_hourly_summary")]
    public class PlayerGameLogHourlySummary: IReportId
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("client_uid")]
        public long ClientUid { get; set; }

        [BsonElement("year")]
        public int Year { get; set; }

        [BsonElement("month")]
        public int Month { get; set; }

        [BsonElement("day")]
        public int Day { get; set; }

        [BsonElement("hour")]
        public int Hour { get; set; }

        [BsonElement("total_gold_add")]
        public long TotalGoldAdd { get; set; }

        [BsonElement("summary_time")]
        public DateTime SummaryTime { get; set; }

        [BsonElement("update_datetime")]
        public DateTime UpdateDateTime { get; set; }
    }
}
