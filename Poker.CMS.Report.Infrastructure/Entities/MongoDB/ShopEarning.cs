using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("shop_earnings")]
    public class ShopEarning : IDbModel
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("pk")]
        public long Pk { get; set; }

        [BsonElement("ga_id")]
        public int GaId { get; set; }

        [BsonElement("agent_id")]
        public int AgentId { get; set; }

        /// <summary>
        /// 代理編號
        /// </summary>
        [BsonElement("agent_name")]
        public string AgentName { get; set; }

        /// <summary>
        /// 訂單號碼
        /// </summary>
        [BsonElement("order_id")]
        public string OrderId { get; set; }

        /// <summary>
        /// 玩家Uid
        /// </summary>
        [BsonElement("uid")]
        public long Uid { get; set; }

        /// <summary>
        /// 代理商玩家編號
        /// </summary>
        [BsonElement("account")]
        public string Account { get; set; }

        /// <summary>
        /// 帳戶暱稱
        /// </summary>
        [BsonElement("nickname")]
        public string? Nickname { get; set; }

        /// <summary>
        /// 商品編號
        /// </summary>
        [BsonElement("product_id")]
        public string ProductId { get; set; }

        /// <summary>
        /// 商品名稱
        /// </summary>
        [BsonElement("product_name")]
        public string ProductName { get; set; }

        /// <summary>
        /// 售價
        /// </summary>
        [BsonElement("gold")]
        public long Gold { get; set; }

        /// <summary>
        /// 遊戲商分成比例
        /// </summary>
        [BsonElement("game_split")]
        public int GameSplit { get; set; }

        /// <summary>
        /// 遊戲商收益
        /// </summary>
        [BsonElement("game_split_gold")]
        public long GameSplitGold { get; set; }

        /// <summary>
        /// 代理商分成比例
        /// </summary>
        [BsonElement("agent_split")]
        public int AgentSplit { get; set; }

        /// <summary>
        /// 代理商收益
        /// </summary>
        [BsonElement("agent_split_gold")]
        public long AgentSplitGold { get; set; }

        /// <summary>
        /// 總代理分成比例
        /// </summary>
        [BsonElement("ga_split")]
        public int GaSplit { get; set; }

        /// <summary>
        /// 總代理收益
        /// </summary>
        [BsonElement("ga_split_gold")]
        public long GaSplitGold { get; set; }

        /// <summary>
        /// 建立時間
        /// </summary>
        [BsonElement("create_time")]
        public DateTime CreateTime { get; set; }
    }
}
