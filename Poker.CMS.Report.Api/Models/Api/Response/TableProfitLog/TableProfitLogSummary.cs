using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.TableProfitLog
{
    public class TableProfitLogSummary
    {
        /// <summary>
        /// 牌桌總數量
        /// </summary>
        [JsonPropertyName("total_number_of_tables")]
        public long TotalNumberOfTables { get; set; }

        /// <summary>
        /// 牌桌總數量-公海
        /// </summary>
        [JsonPropertyName("public_tables")]
        public long PublicTables { get; set; }

        /// <summary>
        /// 牌桌總數量-私海
        /// </summary>
        [JsonPropertyName("private_tables")]
        public long PrivateTables { get; set; }

        /// <summary>
        /// 長牌牌桌總數量
        /// </summary>
        [JsonPropertyName("total_number_of_nlh_tables")]
        public long TotalNumberOfNlhTables { get; set; }

        /// <summary>
        /// 長牌牌桌總數量-公海
        /// </summary>
        [JsonPropertyName("public_nlh_tables")]
        public long PublicNlhTables { get; set; }

        /// <summary>
        /// 長牌牌桌總數量-私海
        /// </summary>
        [JsonPropertyName("private_nlh_tables")]
        public long PrivateNlhTables { get; set; }

        /// <summary>
        /// 短牌牌桌總數量
        /// </summary>
        [JsonPropertyName("total_number_of_six_tables")]
        public long TotalNumberOfSixTables { get; set; }

        /// <summary>
        /// 短牌牌桌總數量-公海
        /// </summary>
        [JsonPropertyName("public_six_tables")]
        public long PublicSixTables { get; set; }

        /// <summary>
        /// 短牌牌桌總數量-私海
        /// </summary>
        [JsonPropertyName("private_six_tables")]
        public long PrivateSixTables { get; set; }

        /// <summary>
        /// 奧馬哈牌桌總數量
        /// </summary>
        [JsonPropertyName("total_number_of_plo_tables")]
        public long TotalNumberOfPloTables { get; set; }

        /// <summary>
        /// 奧馬哈牌桌總數量-公海
        /// </summary>
        [JsonPropertyName("public_plo_tables")]
        public long PublicPloTables { get; set; }

        /// <summary>
        /// 奧馬哈牌桌總數量-私海
        /// </summary>
        [JsonPropertyName("private_plo_tables")]
        public long PrivatePloTables { get; set; }


        /// <summary>
        /// 全押棄牌長牌桌總數量
        /// </summary>
        [JsonPropertyName("total_number_of_aof_nlh_tables")]
        public long TotalNumberOfAoFNLHTables { get; set; }

        /// <summary>
        /// 全押棄牌長牌桌總數量-公海
        /// </summary>
        [JsonPropertyName("public_aof_nlh_tables")]
        public long PublicAoFNLHTables { get; set; }

        /// <summary>
        /// 全押棄牌長牌桌總數量-私海
        /// </summary>
        [JsonPropertyName("private_aof_nlh_tables")]
        public long PrivateAoFNLHTables { get; set; }

        /// <summary>
        /// 全押棄牌奧馬哈牌桌總數量
        /// </summary>
        [JsonPropertyName("total_number_of_aof_plo_tables")]
        public long TotalNumberOfAoFPLOTables { get; set; }

        /// <summary>
        /// 全押棄牌奧馬哈牌桌總數量-公海
        /// </summary>
        [JsonPropertyName("public_aof_plo_tables")]
        public long PublicAoFPLOTables { get; set; }

        /// <summary>
        /// 全押棄牌奧馬哈牌桌總數量-私海
        /// </summary>
        [JsonPropertyName("private_aof_plo_tables")]
        public long PrivateAoFPLOTables { get; set; }

        /// <summary>
        /// 牌桌總投注額
        /// </summary>
        [JsonPropertyName("total_betting_amount")]
        public string TotalBettingAmount { get; set; } = "0";

        /// <summary>
        /// 牌桌總投注額-公海
        /// </summary>
        [JsonPropertyName("public_amount")]
        public string PublicAmount { get; set; } = "0";

        /// <summary>
        /// 牌桌總投注額-私海
        /// </summary>
        [JsonPropertyName("private_amount")]
        public string PrivateAmount { get; set; } = "0";

        /// <summary>
        /// 長牌桌總投注額
        /// </summary>
        [JsonPropertyName("total_betting_nlh_amount")]
        public string TotalBettingNlhAmount { get; set; } = "0";

        /// <summary>
        /// 長牌桌總投注額-公海
        /// </summary>
        [JsonPropertyName("public_nlh_amount")]
        public string PublicNlhAmount { get; set; } = "0";

        /// <summary>
        /// 長牌桌總投注額-私海
        /// </summary>
        [JsonPropertyName("private_nlh_amount")]
        public string PrivateNlhAmount { get; set; } = "0";

        /// <summary>
        /// 短牌桌總投注額
        /// </summary>
        [JsonPropertyName("total_betting_six_amount")]
        public string TotalBettingSixAmount { get; set; } = "0";

        /// <summary>
        /// 短牌桌總投注額-公海
        /// </summary>
        [JsonPropertyName("public_six_amount")]
        public string PublicSixAmount { get; set; } = "0";

        /// <summary>
        /// 短牌桌總投注額-私海
        /// </summary>
        [JsonPropertyName("private_six_amount")]
        public string PrivateSixAmount { get; set; } = "0";

        /// <summary>
        /// 奧馬哈牌桌總投注額
        /// </summary>
        [JsonPropertyName("total_betting_plo_amount")]
        public string TotalBettingPloAmount { get; set; } = "0";

        /// <summary>
        /// 奧馬哈牌桌總投注額-公海
        /// </summary>
        [JsonPropertyName("public_plo_amount")]
        public string PublicPloAmount { get; set; } = "0";

        /// <summary>
        /// 奧馬哈牌桌總投注額-私海
        /// </summary>
        [JsonPropertyName("private_plo_amount")]
        public string PrivatePloAmount { get; set; } = "0";

        /// <summary>
        /// 全押棄牌長牌桌總投注額
        /// </summary>
        [JsonPropertyName("total_betting_aof_nlh_amount")]
        public string TotalBettingAoFNLHAmount { get; set; } = "0";

        /// <summary>
        /// 全押棄牌長牌桌總投注額-公海
        /// </summary>
        [JsonPropertyName("public_aof_nlh_amount")]
        public string PublicAoFNLHAmount { get; set; } = "0";

        /// <summary>
        /// 全押棄牌長牌桌總投注額-私海
        /// </summary>
        [JsonPropertyName("private_aof_nlh_amount")]
        public string PrivateAoFNLHAmount { get; set; } = "0";

        /// <summary>
        /// 全押棄牌奧馬哈牌桌總投注額
        /// </summary>
        [JsonPropertyName("total_betting_aof_plo_amount")]
        public string TotalBettingAoFPLOAmount { get; set; } = "0";

        /// <summary>
        /// 全押棄牌奧馬哈牌桌總投注額-公海
        /// </summary>
        [JsonPropertyName("public_aof_plo_amount")]
        public string PublicAoFPLOAmount { get; set; } = "0";

        /// <summary>
        /// 全押棄牌奧馬哈牌桌總投注額-私海
        /// </summary>
        [JsonPropertyName("private_aof_plo_amount")]
        public string PrivateAoFPLOAmount { get; set; } = "0";
    }
}
