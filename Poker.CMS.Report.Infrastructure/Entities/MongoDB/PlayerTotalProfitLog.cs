using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("player_total_profit_log")]
    public class PlayerTotalProfitLog : IDbModel
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("pk")]
        public long Pk { get; set; }

        /// <summary>
        /// 玩家 Uid
        /// </summary>
        [BsonElement("client_uid")]
        public long ClientUid { get; set; }

        [BsonElement("nickname")]
        public string Nickname { get; set; }

        [BsonElement("account")]
        public string Account { get; set; }

        /// <summary>
        /// 總盈虧
        /// </summary>
        [BsonElement("gold_add")]
        public long GoldAdd { get; set; }

        [BsonElement("start_datetime")]
        public DateTime StartDateTime { get; set; }

        [BsonElement("last_calculated_datetime")]
        public DateTime LastCalculatedDateTime { get; set; }

        /// <summary>
        /// 更新資料時間
        /// </summary>
        [BsonElement("update_datetime")]
        public DateTime UpdateDateTime { get; set; }
    }
}
