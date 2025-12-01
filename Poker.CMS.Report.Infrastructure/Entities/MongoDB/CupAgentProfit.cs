using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("cup_agent_profit")]
    public class CupAgentProfit : IReportId
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("cup_rule_id")]
        public int CupRuleId { get; set; }

        [BsonElement("agent_id")]
        public int AgentId { get; set; }

        [BsonElement("agent_name")]
        public string AgentName { get; set; }

        [BsonElement("start_time")]
        public DateTime StartTime { get; set; }

        [BsonElement("end_time")]
        public DateTime EndTime { get; set; }

        [BsonElement("status")]
        public CupStatus Status { get; set; }

        [BsonElement("name")]
        public string Name { get; set; }

        [BsonElement("type")]
        public CupType Type { get; set; }

        [BsonElement("server_id")]
        public CupServerId ServerId { get; set; }

        [BsonElement("max_seat")]
        public int MaxSeat { get; set; }

        [BsonElement("unbroken_fl")]
        public bool UnbrokenFl { get; set; }

        [BsonElement("register_gold")]
        public long RegisterGold { get; set; }

        [BsonElement("join_ppl")]
        public int JoinPpl { get; set; }

        [BsonElement("all_player")]
        public int AllPlayer { get; set; }

        [BsonElement("buy_in_ppl")]
        public int BuyInPpl { get; set; }

        [BsonElement("total_buy_in_ppl")]
        public int TotalBuyInPpl { get; set; }

        [BsonElement("rebuy_in_ppl")]
        public int RebuyInPpl { get; set; }

        [BsonElement("contribution")]
        public int Contribution { get; set; }

        [BsonElement("total_buy_gold")]
        public long TotalBuyGold { get; set; }

        [BsonElement("total_gold")]
        public long TotalGold { get; set; }

        [BsonElement("total_bonus")]
        public long TotalBonus { get; set; }

        [BsonElement("total_actual_bonus")]
        public long TotalActualBonus { get; set; }

        [BsonElement("min_bonus")]
        public long MinBonus { get; set; }

        [BsonElement("prize_pool_rake")]
        public long PrizePoolRake { get; set; }

        [BsonElement("rake")]
        public long Rake { get; set; }

        [BsonElement("rake_rake")]
        public long RakeRake { get; set; }

        [BsonElement("rake_rake_amount")]
        public long RakeRakeAmount { get; set; }

        [BsonElement("bonus_rake")]
        public long BonusRake { get; set; }

        [BsonElement("bonus_amount")]
        public long BonusAmount { get; set; }

        [BsonElement("service_amount")]
        public long ServiceAmount { get; set; } = 0;

        [BsonElement("distributable_bonus")]
        public long DistributableBonus { get; set; } = 0;

        [BsonElement("allocation_total_purchase_amount")]
        public long AllocationTotalPurchaseAmount { get; set; } = 0;

        [BsonElement("ga_gold_split")]
        public long GaGoldSplit { get; set; }

        [BsonElement("gold_split")]
        public long GoldSplit { get; set; }

        [BsonElement("game_gold_split")]
        public long GameGoldSplit { get; set; }

        [BsonElement("ga_income")]
        public long GaIncome { get; set; }

        [BsonElement("agent_payout")]
        public long AgentPayout { get; set; }

        [BsonElement("agent_income")]
        public long AgentIncome { get; set; }

        [BsonElement("agent_actual_bonus")]
        public long AgentActualBonus { get; set; }

        [BsonElement("game_dev_income")]
        public long GameDevIncome { get; set; }
        [BsonElement("total_game_dev_income")]
        public long TotalGameDevIncome { get; set; }

    }
}