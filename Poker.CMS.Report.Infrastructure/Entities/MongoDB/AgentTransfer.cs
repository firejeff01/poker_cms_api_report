using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("agent_transfer")]
    public class AgentTransfer : IDbModel
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("pk")]
        public long Pk { get; set; }

        [BsonElement("cause")]
        public int Cause { get; set; }

        /// <summary>
        /// 總代理 id
        /// </summary>
        [BsonElement("ga_id")]
        public int GaId { get; set; }

        /// <summary>
        /// GA name
        /// </summary>
        [BsonElement("ga_name")]
        public string GaName { get; set; }

        [BsonElement("ga_company_name")]
        public string GaCompanyName { get; set; }

        [BsonElement("agent_id")]
        public int AgentId { get; set; }

        [BsonElement("agent_name")]
        public string AgentName { get; set; }

        [BsonElement("company_name")]
        public string CompanyName { get; set; }

        [BsonElement("gold_add")]
        public long GoldAdd { get; set; }

        [BsonElement("gold_type")]
        public GoldType GoldType { get; set; }

        [BsonElement("uid")]
        public long Uid { get; set; }

        [BsonElement("client_uid")]
        public long ClientUid { get; set; }

        [BsonElement("player_nickname")]
        public string PlayerNickname { get; set; }

        [BsonElement("gold_old")]
        public long GoldOld { get; set; }

        [BsonElement("gold_new")]
        public long GoldNew { get; set; }

        [BsonElement("create_time")]
        public DateTime CreateTime { get; set; }

        [BsonElement("uid3")]
        public string Uid3 { get; set; }

        [BsonElement("game_id")]
        public int GameId { get; set; }

        [BsonElement("server_id")]
        public int ServerId { get; set; }

        [BsonElement("round_id")]
        public string RoundId { get; set; }

        [BsonElement("error_code")]
        public int ErrorCode { get; set; }

        [BsonElement("account")]
        public string Account { get; set; }

    }
}
