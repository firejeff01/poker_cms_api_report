using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("agent_transfer_summary")]
    public class AgentTransferSummary : ISummaryDbModel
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

        /// <summary>
        /// 總存款額
        /// </summary>
        [BsonElement("deposit")]
        public long Deposit { get; set; }

        /// <summary>
        /// 總提款額
        /// </summary>
        [BsonElement("withdrawal")]
        public long Withdrawal { get; set; }

        /// <summary>
        /// 總存款次數
        /// </summary>
        [BsonElement("deposit_count")]
        public int DepositCount { get; set; }

        /// <summary>
        /// 總提款額次數
        /// </summary>
        [BsonElement("withdrawal_count")]
        public int WithdrawalCount { get; set; }

        /// <summary>
        /// 更新這筆資料時間
        /// </summary>
        [BsonElement("update_time")]
        public DateTime UpdateTime { get; set; }


    }
}