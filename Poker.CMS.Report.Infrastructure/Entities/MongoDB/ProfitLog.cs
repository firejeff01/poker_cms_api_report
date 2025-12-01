using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("profit_log")]
    public class ProfitLog : IDbModel
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("pk")]
        public long Pk { get; set; }

        [BsonElement("uid")]
        public long Uid { get; set; }

        [BsonElement("ga_id")]
        public int GaId { get; set; }

        [BsonElement("agent_id")]
        public int AgentId { get; set; }

        [BsonElement("agent_name")]
        public string AgentName { get; set; }

        /// <summary>
        /// 訂單號碼
        /// </summary>
        [BsonElement("order_id")]
        public string OrderId { get; set; }

        /// <summary>
        /// 玩家編號
        /// </summary>
        [BsonElement("account")]
        public string Account { get; set; }

        /// <summary>
        /// 交易類型
        /// 1: 上分
        /// 2: 下分 
        /// 5: 商城消費
        /// 40: 私人房主提領
        /// </summary>
        [BsonElement("cause")]
        public int Cause { get; set; }

        /// <summary>
        /// 商城收益
        /// </summary>
        [BsonElement("shop_revenue")]
        public long ShopRevenue { get; set; }

        /// <summary>
        /// 商城分成比例
        /// </summary>
        [BsonElement("shop_split")]
        public long ShopSplit { get; set; }

        /// <summary>
        /// 房主提領
        /// </summary>
        [BsonElement("host_withdrawal")]
        public long HostWithdrawal { get; set; }

        /// <summary>
        /// 上分
        /// </summary>
        [BsonElement("deposit")]
        public long Deposit { get; set; }

        /// <summary>
        /// 下分
        /// </summary>
        [BsonElement("withdrawal")]
        public long Withdrawal { get; set; }

        /// <summary>
        /// 交易時間
        /// </summary>
        [BsonElement("date_time")]
        public DateTime DateTime { get; set; }
    }
}
