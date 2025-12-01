using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("ev_earning")]
    public class EvEarning : IDbModel
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("pk")]
        public long Pk { get; set; }

        /// <summary>
        /// 總代理 id
        /// </summary>
        [BsonElement("ga_id")]
        public int GaId { get; set; }

        /// <summary>
        /// 總代理編號
        /// </summary>
        [BsonElement("ga_name")]
        public string GaName { get; set; }

        /// <summary>
        /// 總代理名稱
        /// </summary>
        [BsonElement("ga_company_name")]
        public string GaCompanyName { get; set; }

        [BsonElement("agent_id")]
        public int AgentId { get; set; }

        /// <summary>
        /// 代理編號
        /// </summary>
        [BsonElement("agent_name")]
        public string AgentName { get; set; }

        /// <summary>
        /// 代理名稱
        /// </summary>
        [BsonElement("agent_company_name")]
        public string AgentCompanyName { get; set; }

        [BsonElement("round_id")]
        public string RoundId { get; set; }

        /// <summary>
        /// 收益/支出類型
        /// </summary>
        [BsonElement("income_type")]
        public IncomeType IncomeType { get; set; }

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
        /// 總盈虧 = EV總金額 - EV手續費
        /// </summary>
        [BsonElement("all_gold")]
        public long AllGold { get; set; }

        /// <summary>
        /// EV手續費
        /// </summary>
        [BsonElement("ev_service_fee")]
        public long EvServiceFee { get; set; }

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
        /// 貨幣類型
        /// </summary>
        [BsonElement("gold_type")]
        public int GoldType { get; set; }


        /// <summary>
        /// 牌局所屬
        /// </summary>
        [BsonElement("server_id")]
        public int ServerId { get; set; }

        [BsonElement("sea_type")]
        public SeaType? SeaType { get; set; }

        [BsonElement("table_type")]
        public int? TableType { get; set; }


        /// <summary>
        /// 交易時間
        /// </summary>
        [BsonElement("create_time")]
        public DateTime CreateTime { get; set; }

        [BsonElement("table_id")]
        public int TableId { get; set; }
    }
}
