using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("agent_profit_summary")]
    public class AgentProfitSummary: ISummaryDbModel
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
        /// 分成前收益
        /// </summary>
        [BsonElement("income_gold")]
        public long IncomeGold { get; set; }

        /// <summary>
        /// 代理商分成前收益 (GA跟系統商分成後)
        /// </summary>
        [BsonElement("split_gold")]
        public long SplitGold { get; set; }

        /// <summary>
        /// 代理商(分成後)收益金額
        /// </summary>
        [BsonElement("agent_split_gold")]
        public long AgentSplitGold { get; set; }


        /// <summary>
        /// GA(分成後)收益金額
        /// </summary>
        [BsonElement("ga_split_gold")]
        public long GASplitGold { get; set; }

        // TODO 棄用這個欄位了，但是還沒有刪除
        [BsonElement("count")]
        public int Count { get; set; }

        /// <summary>
        /// 更新這筆資料時間
        /// </summary>
        [BsonElement("update_time")]
        public DateTime UpdateTime { get; set; } = DateTime.Now;
    }
}