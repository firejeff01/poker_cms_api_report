using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("agent_profit_old")]
    public class AgentProfitOld : IDbModel
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("source")]
        public int Source { get; set; }

        [BsonElement("pk")]
        public long Pk { get; set; }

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

        [BsonElement("round_id")]
        public string RoundId { get; set; }

        /// <summary>
        /// 收益/支出類型 (原本叫做 list_type)
        /// </summary>

        [BsonElement("income_type")]
        public string IncomeType { get; set; }

        [BsonElement("income_type_enum")]
        public int IncomeTypeEnum { get; set; }

        /// <summary>
        /// 分成前收益
        /// </summary>
        [BsonElement("income_gold")]
        public long IncomeGold { get; set; }

        /// <summary>
        /// 分成比例
        /// </summary>
        [BsonElement("income_split")]
        public int IncomeSplit { get; set; }

        /// <summary>
        /// 代理商分成比例 = IncomeSplit
        /// </summary>
        [BsonElement("agent_split")]
        public int AgentSplit { get; set; }

        /// <summary>
        /// 代理商(分成後)收益金額
        /// </summary>
        [BsonElement("agent_split_gold")]
        public long AgentSplitGold { get; set; }

        /// <summary>
        /// 保證金結餘
        /// </summary>
        [BsonElement("agent_deposit")]
        public long AgentDeposit { get; set; }

        [BsonElement("gold_type")]
        public int GoldType { get; set; }

        [BsonElement("server_id")]
        public int ServerId { get; set; }

        [BsonElement("create_time")]
        public DateTime CreateTime { get; set; }

        [BsonElement("table_id")]
        public int TableId { get; set; }

        [BsonElement("sea_type")]
        public SeaType? SeaType { get; set; }

        [BsonElement("table_type")]
        public int? TableType { get; set; }

        /// <summary>
        /// 該局的總抽水金額
        /// </summary>
        [BsonElement("all_rake_gold")]
        public long AllRakeGold { get; set; }

        /// <summary>
        /// 總代理商的分成比例(單位0.01%)
        /// </summary>
        [BsonElement("ga_split")]
        public int GaSplit { get; set; }

        /// <summary>
        /// 總代理商的分成收益(單位0.0001)
        /// </summary>
        [BsonElement("ga_split_gold")]
        public long GASplitGold { get; set; }

        /// <summary>
        /// 代理商的分成前收益 (總代理商跟系統商分完之後還沒跟代理商對分的金額)
        /// </summary>
        [BsonElement("split_gold")]
        public long SplitGold { get; set; }

        /// <summary>
        /// 代理商玩家編號 (只有EV的資料才有，遊戲分成的資料會null)
        /// </summary>
        [BsonElement("account")]
        public string? Account { get; set; }

        /// <summary>
        /// 玩家id (只有EV的資料才有，遊戲分成的資料會null)
        /// </summary>
        [BsonElement("uid")]
        public long? Uid { get; set; }
    }
}