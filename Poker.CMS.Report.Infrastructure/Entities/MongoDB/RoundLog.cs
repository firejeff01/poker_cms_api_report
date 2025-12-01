using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("round_log")]
    public class RoundLog: IDbModel
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("pk")]
        public long Pk { get; set; }

        [BsonElement("table_id")]
        public long TableId { get; set; }

        [BsonElement("server_id")]
        public ServerId ServerId { get; set; }

        [BsonElement("round_id")]
        public string RoundId { get; set; }

        [BsonElement("table_create_time")]
        public DateTime TableCreateTime { get; set; }

        [BsonElement("rule_id")]
        public int RuleId { get; set; }

        [BsonElement("max_seat")]
        public int MaxSeat { get; set; }

        [BsonElement("sea_type")]
        public SeaType SeaType { get; set; }

        [BsonElement("is_public")]
        public int IsPublic { get; set; }

        [BsonElement("master_uid")]
        public int MasterUid { get; set; }

        [BsonElement("AF")]
        public AF AF { get; set; }

        [BsonElement("gold_type")]
        public int GoldType { get; set; }

        [BsonElement("sb_gold")]
        public long SbGold { get; set; }

        [BsonElement("bb_gold")]
        public long BbGold { get; set; }

        [BsonElement("ante_gold")]
        public long AnteGold { get; set; }

        [BsonElement("dealer_seat")]
        public int DealerSeat { get; set; }

        [BsonElement("sb_seat")]
        public int SbSeat { get; set; }

        [BsonElement("bb_seat")]
        public int BbSeat { get; set; }

        [BsonElement("pots_all_gold")]
        public long PotsAllGold { get; set; }

        [BsonElement("pots_gold")]
        public string PotsGold { get; set; }

        [BsonElement("board_card_0")]
        public string BoardCard0 { get; set; }

        [BsonElement("board_card_1")]
        public string BoardCard1 { get; set; }

        [BsonElement("board_card_2")]
        public string BoardCard2 { get; set; }

        [BsonElement("round_start_time")]
        public DateTime RoundStartTime { get; set; }

        [BsonElement("round_end_time")]
        public DateTime RoundEndTime { get; set; }

        [BsonElement("details")]
        public string Details { get; set; }

        [BsonElement("rake")]
        public int Rake { get; set; }

        [BsonElement("rake_gold")]
        public long RakeGold { get; set; }

        [BsonElement("ev_gold")]
        public long ev_gold { get; set; }

        [BsonElement("all_dealt_time")]
        public int AllDealtTime { get; set; }

        [BsonElement("ev_buy_count")]
        public int EvBuyCount { get; set; }

        [BsonElement("ev_suck_out_count")]
        public int EvSuckOutCount { get; set; }

        [BsonElement("game_log_0")]
        public string GameLog0 { get; set; }

        [BsonElement("game_log_1")]
        public string GameLog1 { get; set; }

        [BsonElement("game_log_2")]
        public string GameLog2 { get; set; }

        [BsonElement("game_log_3")]
        public string GameLog3 { get; set; }

        [BsonElement("game_log_4")]
        public string GameLog4 { get; set; }

        [BsonElement("winner_nickname")]
        public string WinnerNickname { get; set; }

        [BsonElement("max_card_type")]
        public int MaxCardType { get; set; }

        [BsonElement("max_card_score")]
        public int MaxCardScore { get; set; }

        [BsonElement("master_split")]
        public long MasterSplit { get; set; }

        [BsonElement("master_split_gold")]
        public long MasterSplitGold { get; set; }

        [BsonElement("system_split_gold")]
        public long SystemSplitGold { get; set; }

        [BsonElement("max_rake_gold")]
        public long MaxRakeGold { get; set; }

        [BsonElement("max_rake_gold4")]
        public long MaxRakeGold4 { get; set; }
    }
}
