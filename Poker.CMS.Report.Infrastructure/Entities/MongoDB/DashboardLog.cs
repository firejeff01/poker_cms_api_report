using System.Text.Json.Serialization;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB
{
    [CollectionName("dashboard_log")]
    public class DashboardLog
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

        [BsonElement("total_profit")]
        public long TotalProfit { get; set; }

        [BsonElement("total_revenue_chart_growing_up")]
        public long TotalProfitGrowth { get; set; }

        [BsonElement("total_revenue_chart_trend")]
        public DataTrend TotalProfitTrend { get; set; }

        [BsonElement("month_profit")]
        public long MonthProfit { get; set; }

        [BsonElement("orders_chart_growing_up")]
        public long MonthProfitGrowth { get; set; }

        [BsonElement("orders_chart_trend")]
        public DataTrend MonthProfitTrend { get; set; }

        [BsonElement("round_count")]
        public long Rounds { get; set; }

        [BsonElement("total_game_board_growing_up")]
        public long RoundsGrowth { get; set; }

        [BsonElement("total_game_board_trend")]
        public DataTrend RoundsTrend { get; set; }

        [BsonElement("agent_count")]
        public long Agents { get; set; }

        [BsonElement("total_company_name_growing_up")]
        public long AgentsGrowth { get; set; }

        [BsonElement("total_company_name_trend")]
        public DataTrend AgentsTrend { get; set; }

        [BsonElement("player_count")]
        public long Players { get; set; }

        [BsonElement("total_player_growing_up")]
        public long PlayersGrowth { get; set; }

        [BsonElement("total_player_trend")]
        public DataTrend PlayersTrend { get; set; }

        [BsonElement("player_in_game_count")]
        public long PlayersInGame { get; set; }

        [BsonElement("online_game_player_growing_up")]
        public long PlayersInGameMax { get; set; }

        [BsonElement("deposit_amount")]
        public long Deposit { get; set; }

        [BsonElement("game_deposit_amount_growing_up")]
        public long DepositAmountGrowth { get; set; }

        [JsonPropertyName("game_deposit_amount_trend")]
        public DataTrend DepositTrend { get; set; }

        [BsonElement("withdraw_amount")]
        public long Withdrawal { get; set; }

        [BsonElement("game_withdrawal_amount_growing_up")]
        public long WithdrawAmountGrowth { get; set; }

        [BsonElement("game_withdrawal_amount_trend")]
        public DataTrend WithdrawTrend { get; set; }

        [BsonElement("online_people")]
        public long OnlinePlayer { get; set; }

        [BsonElement("online_player_max")]
        public long OnlinePlayerMax { get; set; }

        [BsonElement("online_player_Increase")]
        public long OnlinePlayerIncrease { get; set; }

        [BsonElement("online_player_trend")]
        public DataTrend OnlinePlayerTrend { get; set; }

        [BsonElement("public_sea_agent_count")]
        public long PublicSeaAgents { get; set; }

        [BsonElement("public_sea_agent_growing_up")]
        public long PublicSeaAgentsGrowth { get; set; }

        [BsonElement("public_sea_agent_trend")]
        public DataTrend PublicSeaAgentsTrend { get; set; }

        [BsonElement("public_sea_player_count")]
        public long PublicSeaPlayers { get; set; }

        [BsonElement("public_sea_table_count")]
        public long PublicSeaTables { get; set; }

        [JsonPropertyName("public_sea_table_growing_up")]
        public long PublicSeaTablesGrowth { get; set; }

        [JsonPropertyName("public_sea_table_trend")]
        public DataTrend PublicSeaTablesTrend { get; set; }

        [BsonElement("margin_amount")]
        public long MarginAmount { get; set; }

        [BsonElement("security_deposit_amount_growing_up")]
        public long MarginAmountGrowth { get; set; }

        [BsonElement("security_deposit_amount_trend")]
        public DataTrend MarginAmountTrend { get; set; }

        [BsonElement("account_amount")]
        public int AccountAmount { get; set; }
    }
}
