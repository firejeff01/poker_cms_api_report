using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("ev_cashout_log_summary")]
    public class EVCashoutLogSummary : ISummaryDbModel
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

        /// <summary>
        /// EV返現總金額(USD)
        /// </summary>
        [BsonElement("ev_totalAmount")]
        public long EvTotalAmount { get; set; }

        /// <summary>
        /// EV總收益(USD)
        /// </summary>
        [BsonElement("ev_totalBonus")]
        public long EvTotalBonus { get; set; }

        /// <summary>
        /// 總EV返現次數
        /// </summary>
        [BsonElement("ev_totalCount")]
        public int EvTotalCount { get; set; }

        /// <summary>
        /// 總EV返現接受次數
        /// </summary>
        [BsonElement("ev_acceptCount")]
        public int EvAcceptCount { get; set; }

        /// <summary>
        /// 總EV返現拒絕次數
        /// </summary>
        [BsonElement("ev_rejectCount")]
        public int EvRejectCount { get; set; }
    }
}
