using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("table_profit_log")]
    public class TableProfitLog : IReportId
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("table_id")]
        public long TableId { get; set; }

        [BsonElement("server_id")]
        public int ServerId { get; set; }

        [BsonElement("ga_id")]
        public int GaId { get; set; }

        [BsonElement("agent_id")]
        public int AgentId { get; set; }

        [BsonElement("agent_name")]
        public string AgentName { get; set; }

        [BsonElement("rule_id")]
        public int RuleId { get; set; }

        [BsonElement("game_nickname")]
        public string GameNickname { get; set; }

        [BsonElement("max_player")]
        public int MaxPlayer { get; set; }

        [BsonElement("ante_gold")]
        public long AnteGold { get; set; }

        [BsonElement("sb_gold")]
        public long SbGold { get; set; }

        [BsonElement("bb_gold")]
        public long BbGold { get; set; }

        [BsonElement("min_buy_gold")]
        public long MinBuyGold { get; set; }

        [BsonElement("max_buy_gold")]
        public long MaxBuyGold { get; set; }

        [BsonElement("gold_type")]
        public int GoldType { get; set; }

        [BsonElement("rule_lv")]
        public int RuleLv { get; set; }

        [BsonElement("sea_type")]
        public int SeaType { get; set; }

        [BsonElement("is_public")]
        public int IsPublic { get; set; }

        [BsonElement("rake")]
        public long Rake { get; set; }

        [BsonElement("max_rake_gold")]
        public long MaxRakeGold { get; set; }

        [BsonElement("max_rake_gold4")]
        public long MaxRakeGold4 { get; set; }

        [BsonElement("agent_split_gold")]
        public long AgentSplitGold { get; set; }

        [BsonElement("round_count")]
        public int RoundCount { get; set; }

        [BsonElement("pots_all_gold")]
        public long PotsAllGold { get; set; }

        [BsonElement("rake_gold")]
        public long RakeGold { get; set; }

        [BsonElement("create_time")]
        public DateTime CreateTime { get; set; }

        [BsonElement("start_datetime")]
        public DateTime StartDateTime { get; set; }

        [BsonElement("end_datetime")]
        public DateTime EndDateTime { get; set; }

        [BsonElement("update_datetime")]
        public DateTime UpdateDateTime { get; set; }
    }
}
