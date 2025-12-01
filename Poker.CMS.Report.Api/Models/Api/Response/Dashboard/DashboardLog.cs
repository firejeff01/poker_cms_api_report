using System.Text.Json.Serialization;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Api.Models.Api.Response.Dashboard
{
    public class DashboardLog
    {
        /// <summary>
        /// 總收益
        /// </summary>
        [JsonPropertyName("total_revenue_chart_total")]
        public string TotalProfit { get; set; } = "0";

        /// <summary>
        /// 自上周以來_總收益
        /// </summary>
        [JsonPropertyName("total_revenue_chart_growing_up")]
        public string TotalProfitGrowth { get; set; } = "0";

        /// <summary>
        /// 總收益變化趨勢
        /// </summary>
        [JsonPropertyName("total_revenue_chart_trend")]
        public DataTrend TotalProfitTrend { get; set; }

        /// <summary>
        /// 本月收益
        /// </summary>
        [JsonPropertyName("orders_chart_total")]
        public string MonthProfit { get; set; } = "0";

        /// <summary>
        /// 自上周以來_本月收益
        /// </summary>
        [JsonPropertyName("orders_chart_growing_up")]
        public string MonthProfitGrowth { get; set; } = "0";

        /// <summary>
        /// 本月收益有無增長
        /// </summary>
        [JsonPropertyName("orders_chart_trend")]
        public DataTrend MonthProfitTrend { get; set; }

        /// <summary>
        /// 遊戲牌局總數
        /// </summary>
        [JsonPropertyName("total_game_board_total")]
        public string Rounds { get; set; } = "0";

        /// <summary>
        /// 自上周以來_遊戲牌局總數
        /// </summary>
        [JsonPropertyName("total_game_board_growing_up")]
        public string RoundsGrowth { get; set; } = "0";

        /// <summary>
        /// 遊戲牌局總數有無增長
        /// </summary>
        [JsonPropertyName("total_game_board_trend")]
        public DataTrend RoundsTrend { get; set; }

        /// <summary>
        /// 代理總數
        /// </summary>
        [JsonPropertyName("total_company_name_total")]
        public string Agents { get; set; } = "0";

        /// <summary>
        /// 自上周以來_代理總數
        /// </summary>
        [JsonPropertyName("total_company_name_growing_up")]
        public string AgentsGrowth { get; set; } = "0";

        /// <summary>
        /// 代理總數有無增長
        /// </summary>
        [JsonPropertyName("total_company_name_trend")]
        public DataTrend AgentsTrend { get; set; }

        /// <summary>
        /// 玩家總數
        /// </summary>
        [JsonPropertyName("total_player_total")]
        public string Players { get; set; } = "0";

        /// <summary>
        /// 自上周以來_玩家總數
        /// </summary>
        [JsonPropertyName("total_player_growing_up")]
        public string PlayersGrowth { get; set; } = "0";

        /// <summary>
        /// 玩家總數有無增長
        /// </summary>
        [JsonPropertyName("total_player_trend")]
        public DataTrend PlayersTrend { get; set; }

        /// <summary>
        /// 遊戲中人數
        /// </summary>
        [JsonPropertyName("online_game_player_total")]
        public string PlayersInGame { get; set; } = "0";

        /// <summary>
        /// 最高遊戲人數
        /// </summary>
        [JsonPropertyName("online_game_player_growing_up")]
        public string PlayersInGameMax { get; set; } = "0";

        /// <summary>
        /// 遊戲存款金額
        /// </summary>
        [JsonPropertyName("game_deposit_amount_total")]
        public string DepositAmount { get; set; } = "0";

        /// <summary>
        /// 自上周以來_遊戲存款金額
        /// </summary>
        [JsonPropertyName("game_deposit_amount_growing_up")]
        public string DepositAmountGrowth { get; set; } = "0";

        /// <summary>
        /// 遊戲存款有無增長
        /// </summary>
        [JsonPropertyName("game_deposit_amount_trend")]
        public DataTrend DepositTrend { get; set; }

        /// <summary>
        /// 遊戲提款金額
        /// </summary>
        [JsonPropertyName("game_withdrawal_amount_total")]
        public string WithdrawAmount { get; set; } = "0";

        /// <summary>
        /// 自上周以來_遊戲提款金額
        /// </summary>
        [JsonPropertyName("game_withdrawal_amount_growing_up")]
        public string WithdrawAmountGrowth { get; set; } = "0";

        /// <summary>
        /// 遊戲提款有無增長
        /// </summary>
        [JsonPropertyName("game_withdrawal_amount_trend")]
        public DataTrend WithdrawTrend { get; set; }

        /// <summary>
        /// 線上人數
        /// </summary>
        [JsonPropertyName("online_player_now")]
        public string OnlinePlayer { get; set; } = "0";

        /// <summary>
        /// 自上周以來_最高線上人數
        /// </summary>
        [JsonPropertyName("online_player_max")]
        public string OnlinePlayerMax { get; set; } = "0";

        /// <summary>
        /// 自上周以來_線上人數差異數
        /// </summary>
        [JsonPropertyName("online_player_Increase")]
        public string OnlinePlayerIncrease { get; set; } = "0";

        /// <summary>
        /// 線上人數有無增長
        /// </summary>
        [JsonPropertyName("online_player_trend")]
        public DataTrend OnlinePlayerTrend { get; set; }

        /// <summary>
        /// 公海代理總數
        /// </summary>
        [JsonPropertyName("sea_public_company_total")]
        public string PublicSeaAgents { get; set; } = "0";

        /// <summary>
        /// 自上周以來_公海代理總數
        /// </summary>
        [JsonPropertyName("sea_public_company_growing_up")]
        public string PublicSeaAgentsGrowth { get; set; } = "0";

        /// <summary>
        /// 公海代理總數有無增長
        /// </summary>
        [JsonPropertyName("sea_public_company_trend")]
        public DataTrend PublicSeaAgentsTrend { get; set; }

        /// <summary>
        /// 公海玩家開桌總數
        /// </summary>
        [JsonPropertyName("sea_public_player_total")]
        public string PublicSeaPlayers { get; set; } = "0";

        /// <summary>
        /// 自上周以來_公海玩家開桌總數
        /// </summary>
        [JsonPropertyName("sea_public_player_growing_up")]
        public string PublicSeaPlayersGrowth { get; set; } = "0";

        /// <summary>
        /// 公海玩家開桌總數有無增長
        /// </summary>
        [JsonPropertyName("sea_public_player_trend")]
        public DataTrend PublicSeaPlayersTrend { get; set; }

        /// <summary>
        /// 公海牌桌總數
        /// </summary>
        [JsonPropertyName("sea_public_table_total")]
        public string PublicSeaTables { get; set; } = "0";

        /// <summary>
        /// 自上周以來_公海牌桌總數
        /// </summary>
        [JsonPropertyName("sea_public_table_growing_up")]
        public string PublicSeaTablesGrowth { get; set; } = "0";

        /// <summary>
        /// 公海牌桌總數有無增長
        /// </summary>
        [JsonPropertyName("sea_public_table_trend")]
        public DataTrend PublicSeaTablesTrend { get; set; }

        /// <summary>
        /// 保證金
        /// </summary>
        [JsonPropertyName("security_deposit_amount_total")]
        public string MarginAmount { get; set; } = "0";

        /// <summary>
        /// 自上周以來_保證金
        /// </summary>
        [JsonPropertyName("security_deposit_amount_growing_up")]
        public string MarginAmountGrowth { get; set; } = "0";

        /// <summary>
        /// 保證金有無增長
        /// </summary>
        [JsonPropertyName("security_deposit_amount_trend")]
        public DataTrend MarginAmountTrend { get; set; }

        /// <summary>
        /// 玩家會員總數
        /// </summary>
        [JsonPropertyName("account_amount")]
        public string AccountAmount { get; set; } = "0";

        /// <summary>
        /// 遊戲局數比例
        /// </summary>
        [JsonPropertyName("game_proportions")]
        public List<List<string>> GameProportions { get; set; }
    }
}
