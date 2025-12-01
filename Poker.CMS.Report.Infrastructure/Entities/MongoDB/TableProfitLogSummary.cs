using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("table_profit_log_summary")]
    public class TableProfitLogSummary : ISummaryDbModel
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
        /// 牌桌總數量
        /// </summary>
        [BsonElement("total_number_of_tables")]
        public long TotalNumberOfTables { get; set; }

        /// <summary>
        /// 牌桌總數量-公海
        /// </summary>
        [BsonElement("public_tables")]
        public long PublicTables { get; set; }

        /// <summary>
        /// 牌桌總數量-私海
        /// </summary>
        [BsonElement("private_tables")]
        public long PrivateTables { get; set; }

        /// <summary>
        /// 長牌牌桌總數量
        /// </summary>
        [BsonElement("total_number_of_nlh_tables")]
        public long TotalNumberOfNlhTables { get; set; }

        /// <summary>
        /// 長牌牌桌總數量-公海
        /// </summary>
        [BsonElement("public_nlh_tables")]
        public long PublicNlhTables { get; set; }

        /// <summary>
        /// 長牌牌桌總數量-私海
        /// </summary>
        [BsonElement("private_nlh_tables")]
        public long PrivateNlhTables { get; set; }

        /// <summary>
        /// 短牌牌桌總數量
        /// </summary>
        [BsonElement("total_number_of_six_tables")]
        public long TotalNumberOfSixTables { get; set; }

        /// <summary>
        /// 短牌牌桌總數量-公海
        /// </summary>
        [BsonElement("public_six_tables")]
        public long PublicSixTables { get; set; }

        /// <summary>
        /// 短牌牌桌總數量-私海
        /// </summary>
        [BsonElement("private_six_tables")]
        public long PrivateSixTables { get; set; }

        /// <summary>
        /// 奧馬哈牌桌總數量
        /// </summary>
        [BsonElement("total_number_of_plo_tables")]
        public long TotalNumberOfPloTables { get; set; }

        /// <summary>
        /// 奧馬哈牌桌總數量-公海
        /// </summary>
        [BsonElement("public_plo_tables")]
        public long PublicPloTables { get; set; }

        /// <summary>
        /// 奧馬哈牌桌總數量-私海
        /// </summary>
        [BsonElement("private_plo_tables")]
        public long PrivatePloTables { get; set; }


        /// <summary>
        /// 全押棄牌長牌桌總數量
        /// </summary>
        [BsonElement("total_number_of_aof_nlh_tables")]
        public long TotalNumberOfAoFNLHTables { get; set; }

        /// <summary>
        /// 全押棄牌長牌桌總數量-公海
        /// </summary>
        [BsonElement("public_aof_nlh_tables")]
        public long PublicAoFNLHTables { get; set; }

        /// <summary>
        /// 全押棄牌長牌桌總數量-私海
        /// </summary>
        [BsonElement("private_aof_nlh_tables")]
        public long PrivateAoFNLHTables { get; set; }

        /// <summary>
        /// 全押棄牌奧馬哈牌桌總數量
        /// </summary>
        [BsonElement("total_number_of_aof_plo_tables")]
        public long TotalNumberOfAoFPLOTables { get; set; }

        /// <summary>
        /// 全押棄牌奧馬哈牌桌總數量-公海
        /// </summary>
        [BsonElement("public_aof_plo_tables")]
        public long PublicAoFPLOTables { get; set; }

        /// <summary>
        /// 全押棄牌奧馬哈牌桌總數量-私海
        /// </summary>
        [BsonElement("private_aof_plo_tables")]
        public long PrivateAoFPLOTables { get; set; }

        /// <summary>
        /// 體驗館-德州撲克牌桌總數量
        /// </summary>
        [BsonElement("total_number_of_test_nlh_tables")]
        public long TotalNumberOfTestNLHTables { get; set; }

        /// <summary>
        /// 體驗館-德州撲克牌桌總數量-公海
        /// </summary>
        [BsonElement("public_test_nlh_tables")]
        public long PublicTestNLHTables { get; set; }

        /// <summary>
        /// 體驗館-德州撲克牌桌總數量-私海
        /// </summary>
        [BsonElement("private_test_nlh_tables")]
        public long PrivateTestNLHTables { get; set; }

        /// <summary>
        /// 體驗館-短牌桌總數量
        /// </summary>
        [BsonElement("total_number_of_test_six_plus_tables")]
        public long TotalNumberOfTestSixPlusTables { get; set; }

        /// <summary>
        /// 體驗館-短牌桌總數量-公海
        /// </summary>
        [BsonElement("public_test_six_plus_tables")]
        public long PublicTestSixPlusTables { get; set; }

        /// <summary>
        /// 體驗館-短牌桌總數量-私海
        /// </summary>
        [BsonElement("private_test_six_plus_tables")]
        public long PrivateTestSixPlusTables { get; set; }

        /// <summary>
        /// 體驗館-奧馬哈牌桌總數量
        /// </summary>
        [BsonElement("total_number_of_test_plo_tables")]
        public long TotalNumberOfTestPLOTables { get; set; }

        /// <summary>
        /// 體驗館-奧馬哈牌桌總數量-公海
        /// </summary>
        [BsonElement("public_test_plo_tables")]
        public long PublicTestPLOTables { get; set; }

        /// <summary>
        /// 體驗館-奧馬哈牌桌總數量-私海
        /// </summary>
        [BsonElement("private_test_plo_tables")]
        public long PrivateTestPLOTables { get; set; }


        /// <summary>
        /// 牌桌總投注額
        /// </summary>
        [BsonElement("total_betting_amount")]
        public long TotalBettingAmount { get; set; }

        /// <summary>
        /// 牌桌總投注額-公海
        /// </summary>
        [BsonElement("public_amount")]
        public long PublicAmount { get; set; }

        /// <summary>
        /// 牌桌總投注額-私海
        /// </summary>
        [BsonElement("private_amount")]
        public long PrivateAmount { get; set; }

        /// <summary>
        /// 長牌桌總投注額
        /// </summary>
        [BsonElement("total_betting_nlh_amount")]
        public long TotalBettingNlhAmount { get; set; }

        /// <summary>
        /// 長牌桌總投注額-公海
        /// </summary>
        [BsonElement("public_nlh_amount")]
        public long PublicNlhAmount { get; set; }

        /// <summary>
        /// 長牌桌總投注額-私海
        /// </summary>
        [BsonElement("private_nlh_amount")]
        public long PrivateNlhAmount { get; set; }

        /// <summary>
        /// 短牌桌總投注額
        /// </summary>
        [BsonElement("total_betting_six_amount")]
        public long TotalBettingSixAmount { get; set; }

        /// <summary>
        /// 短牌桌總投注額-公海
        /// </summary>
        [BsonElement("public_six_amount")]
        public long PublicSixAmount { get; set; }

        /// <summary>
        /// 短牌桌總投注額-私海
        /// </summary>
        [BsonElement("private_six_amount")]
        public long PrivateSixAmount { get; set; }

        /// <summary>
        /// 奧馬哈牌桌總投注額
        /// </summary>
        [BsonElement("total_betting_plo_amount")]
        public long TotalBettingPloAmount { get; set; }

        /// <summary>
        /// 奧馬哈牌桌總投注額-公海
        /// </summary>
        [BsonElement("public_plo_amount")]
        public long PublicPloAmount { get; set; }

        /// <summary>
        /// 奧馬哈牌桌總投注額-私海
        /// </summary>
        [BsonElement("private_plo_amount")]
        public long PrivatePloAmount { get; set; }
                
        /// <summary>
        /// 全押棄牌長牌桌總投注額
        /// </summary>
        [BsonElement("total_betting_aof_nlh_amount")]
        public long TotalBettingAoFNLHAmount { get; set; }

        /// <summary>
        /// 全押棄牌長牌桌總投注額-公海
        /// </summary>
        [BsonElement("public_aof_nlh_amount")]
        public long PublicAoFNLHAmount { get; set; }

        /// <summary>
        /// 全押棄牌長牌桌總投注額-私海
        /// </summary>
        [BsonElement("private_aof_nlh_amount")]
        public long PrivateAoFNLHAmount { get; set; }

        /// <summary>
        /// 全押棄牌奧馬哈牌桌總投注額
        /// </summary>
        [BsonElement("total_betting_aof_plo_amount")]
        public long TotalBettingAoFPLOAmount { get; set; }

        /// <summary>
        /// 全押棄牌奧馬哈牌桌總投注額-公海
        /// </summary>
        [BsonElement("public_aof_plo_amount")]
        public long PublicAoFPLOAmount { get; set; }

        /// <summary>
        /// 全押棄牌奧馬哈牌桌總投注額-私海
        /// </summary>
        [BsonElement("private_aof_plo_amount")]
        public long PrivateAoFPLOAmount { get; set; }

        /// <summary>
        /// 體驗館-德州撲克牌桌總投注額
        /// </summary>
        [BsonElement("total_betting_test_nlh_amount")]
        public long TotalBettingTestNLHAmount { get; set; }

        /// <summary>
        /// 體驗館-德州撲克牌桌總投注額-公海
        /// </summary>
        [BsonElement("public_test_nlh_amount")]
        public long PublicTestNLHAmount { get; set; }

        /// <summary>
        /// 體驗館-德州撲克牌桌總投注額-私海
        /// </summary>
        [BsonElement("private_test_nlh_amount")]
        public long PrivateTestNLHAmount { get; set; }

        /// <summary>
        /// 體驗館-短牌桌總投注額
        /// </summary>
        [BsonElement("total_betting_test_six_plus_amount")]
        public long TotalBettingTestSixPlusAmount { get; set; }

        /// <summary>
        /// 體驗館-短牌桌總投注額-公海
        /// </summary>
        [BsonElement("public_test_six_plus_amount")]
        public long PublicTestSixPlusAmount { get; set; }

        /// <summary>
        /// 體驗館-短牌桌總投注額-私海
        /// </summary>
        [BsonElement("private_test_six_plus_amount")]
        public long PrivateTestSixPlusAmount { get; set; }

        /// <summary>
        /// 體驗館-奧馬哈牌桌總投注額
        /// </summary>
        [BsonElement("total_betting_test_plo_amount")]
        public long TotalBettingTestPLOAmount { get; set; }

        /// <summary>
        /// 體驗館-奧馬哈牌桌總投注額-公海
        /// </summary>
        [BsonElement("public_test_plo_amount")]
        public long PublicTestPLOAmount { get; set; }

        /// <summary>
        /// 體驗館-奧馬哈牌桌總投注額-私海
        /// </summary>
        [BsonElement("private_test_plo_amount")]
        public long PrivateTestPLOAmount { get; set; }
    }
}
