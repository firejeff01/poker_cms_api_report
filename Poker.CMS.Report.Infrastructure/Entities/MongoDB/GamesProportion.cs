using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("games_proportion")]
    public class GamesProportion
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

        [BsonElement("nlh_count")]
        public int NLHCount { get; set; }

        [BsonElement("six_plus_count")]
        public int SixPlusCount { get; set; }

        [BsonElement("plo_count")]
        public int PLOCount { get; set; }

        [BsonElement("aof_nlh_count")]
        public int AoFNLHCount { get; set; }

        [BsonElement("aof_plo_count")]
        public int AoFPLOCount { get; set; }

        [BsonElement("test_nlh_count")]
        public int TestNLHCount { get; set; }

        [BsonElement("test_six_plus_count")]
        public int TestSixPlusCount { get; set; }

        [BsonElement("test_plo_count")]
        public int TestPLOCount { get; set; }

        [BsonElement("nlh")]
        public string NLHPercent { get; set; } = "0%";

        [BsonElement("six_plus")]
        public string SixPlusPercent { get; set; } = "0%";

        [BsonElement("plo")]
        public string PLOPercent { get; set; } = "0%";

        [BsonElement("aof_nlh")]
        public string AoFNLHPercent { get; set; } = "0%";

        [BsonElement("aof_plo")]
        public string AoFPLOPercent { get; set; } = "0%";

        [BsonElement("test_nlh")]
        public string TestNLHPercent { get; set; } = "0%";

        [BsonElement("test_six_plus")]
        public string TestSixPlusPercent { get; set; } = "0%";

        [BsonElement("test_plo")]
        public string TestPLOPercent { get; set; } = "0%";
    }
}
