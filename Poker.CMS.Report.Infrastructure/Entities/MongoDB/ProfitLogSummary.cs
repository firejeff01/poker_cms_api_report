using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("profit_log_summary")]
    public class ProfitLogSummary : ISummaryDbModel
    {
        [BsonElement("id")]
        public string Id { get; set; }

        [BsonElement("date_mode")]
        public string DateMode { get; set; }

        [BsonElement("start_datetime")]
        public DateTime StartDateTime { get; set; }

        [BsonElement("end_datetime")]
        public DateTime EndDateTime { get; set; }

        [BsonElement("ga_id")]
        public int? GaId { get; set; }

        [BsonElement("agent_id")]
        public int? AgentId { get; set; }

        [BsonElement("update_time")]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 商城收益總額
        /// </summary>
        [BsonElement("shop_revenue")]
        public long ShopRevenue { get; set; }

        /// <summary>
        /// 房主提領總額
        /// </summary>
        [BsonElement("host_withdrawal")]
        public long HostWithdrawal { get; set; }

        /// <summary>
        /// 上分總額
        /// </summary>
        [BsonElement("deposit")]
        public long Deposit { get; set; }

        /// <summary>
        /// 下分總額
        /// </summary>
        [BsonElement("withdrawal")]
        public long Withdrawal { get; set; }
    }
}
