using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [BsonIgnoreExtraElements]
    [CollectionName("agent_profit")]
    public class AgentProfit : IDbModel
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("pk")]
        public long Pk { get; set; }

        /// <summary>
        /// 資料類別
        /// </summary>
        [BsonElement("record_type")]
        public RecordType RecordType { get; set; }

        /// <summary>
        /// 總代理 id
        /// </summary>
        [BsonElement("ga_id")]
        public int? GaId { get; set; }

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
        public int? AgentId { get; set; }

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
        /// 抽水比例
        /// </summary>
        [BsonElement("rake")]
        public int Rake { get; set; }

        /// <summary>
        /// 總抽水
        /// </summary>
        [BsonElement("all_rake_gold")]
        public long AllRakeGold { get; set; }

        /// <summary>
        /// 房主分成比例
        /// </summary>
        [BsonElement("master_split")]
        public int MasterSplit { get; set; }

        /// <summary>
        /// 房主分成金額
        /// </summary>
        [BsonElement("master_split_gold")]
        public long MasterSplitGold { get; set; }

        /// <summary>
        /// 扣減房主後的抽水金額
        /// </summary>
        [BsonElement("rake_gold_excluding_host_share")]
        public long RakeGoldExcludingHostShare { get; set; }

        /// <summary>
        /// 代理商的貢獻比例
        /// </summary>
        [BsonElement("agent_contribution_split")]
        public int AgentContributionSplit { get; set; }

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

        [BsonElement("server_id")]
        public int ServerId { get; set; }

        [BsonElement("sea_type")]
        public SeaType? SeaType { get; set; }

        [BsonElement("table_id")]
        public int TableId { get; set; }

        [BsonElement("table_type")]
        public int? TableType { get; set; }

        /// <summary>
        /// 交易時間
        /// </summary>
        [BsonElement("create_time")]
        public DateTime CreateTime { get; set; }
    }
}
