using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("ev_cashout_log")]
    public class EVCashoutLog : IDbModel
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("pk")]
        public long Pk { get; set; }

        [BsonElement("table_id")]
        public long TableId { get; set; }

        [BsonElement("ga_id")]
        public int GaId { get; set; }

        [BsonElement("agent_id")]
        public int AgentId { get; set; }

        [BsonElement("agent_name")]
        public string AgentName { get; set; }

        [BsonElement("nickname")]
        public string Nickname { get; set; }

        [BsonElement("account")]
        public string Account { get; set; }

        [BsonElement("uid")]
        public long Uid { get; set; }

        [BsonElement("client_uid")]
        public long ClientUid { get; set; }

        [BsonElement("round_id")]
        public string RoundId { get; set; }

        [BsonElement("all_pots")]
        public int AllPots { get; set; }

        [BsonElement("round_type")]
        public int RoundType { get; set; }

        [BsonElement("Hand_card")]
        public string HandCard { get; set; }

        [BsonElement("Board_card")]
        public string BoardCard { get; set; }

        [BsonElement("pots_all_gold")]
        public long PotsAllGold { get; set; }

        [BsonElement("ev_gold")]
        public long EvGold { get; set; }

        [BsonElement("ev_earnings")]
        public long EvEarnings { get; set; }

        [BsonElement("win_rate")]
        public long WinRate { get; set; }

        [BsonElement("is_buy")]
        public int IsBuy { get; set; }

        [BsonElement("is_win")]
        public int IsWin { get; set; }

        [BsonElement("get_pots")]
        public int GetPots { get; set; }

        [BsonElement("ev_time")]
        public DateTime EvTime { get; set; }

        [BsonElement("round_start_time")]
        public DateTime RoundStartTime { get; set; }

        [BsonElement("round_end_time")]
        public DateTime RoundEndTime { get; set; }

    }
}
