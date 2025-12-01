using Dapper;
using Microsoft.Extensions.Options;
using MySql.Data.MySqlClient;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Texas.Interface;
using Poker.CMS.Report.Shared.Settings;
using RoundSeatLog = Poker.CMS.Report.Infrastructure.Entities.Texas.RoundSeatLog;

namespace Poker.CMS.Report.Infrastructure.Repositories.Texas
{
    /// <summary>
    /// 牌局座位記錄
    /// </summary>
    public class RoundSeatLogRepository : IMigrateDataRepository<RoundSeatLog>, IRoundSeatLogRepository
    {
        private string _connectString;

        /// <summary>
        /// migration 固定不變的條件
        /// </summary>

        private readonly string sqlBase = @"SELECT
                        id,
                        round_id,
                        server_id,
                        server_nickname AS game_nickname,
                        table_id,
                        table_create_time,
                        rule_id,
                        seat_id,
                        ga_id,
                        agent_id,
                        uid,
                        card,
                        max_card_0,
                        max_card_1,
                        max_card_2,
                        AF,
                        gold_type,
                        buy_ev_gold,
                        contribution,
                        contribution_ratio,
                        pots_all_gold,
                        gold_old,
                        gold_add,
                        gold_new,
                        round_start_time,
                        round_end_time,
                        winner_nickname,
                        max_card_type,
                        max_card_score,
                        fl,
                        ante_gold,
                        sb_gold,
                        bb_gold,
                        sea_type,
                        is_public,
                        company_name,
                        client_uid,
                        nickname,
                        board_card_0,
                        board_card_1,
                        board_card_2,
                        rake,
                        rake_gold - master_split_gold AS rake_gold,
                        master_split_gold,
                        ga_split,
                        agent_split,
                        agent_split_gold,
                        ga_ev_split,
                        agent_ev_split,
                        agent_ev_split_gold,
                        agent_split_all_gold,
                        ip,
                        machine_code,
                        ga_split_gold,
                        ga_ev_split_gold,
                        all_in_sec,
                        avg_bet_sec,
                        avg_bet_error_sec,
                        seat_sort
                        FROM _texas.round_seat_log ";

        private readonly string startId = @"id >= @StartId ";
        private readonly string migrationSqlCondition = @"gold_type = 1 AND client_uid <> 0 AND round_end_time <= @EndTime";

        public RoundSeatLogRepository(IOptions<ConnectionStrings> config)
        {
            _connectString = config.Value.MySQL.Texas;
        }

        public async Task<IEnumerable<RoundSeatLog>> GetListAsync(long startId, int batchSize, DateTime endTime)
        {
            var parameters = new { StartId = startId, EndTime = endTime, BatchSize = batchSize };
            using (var conn = new MySqlConnection(_connectString))
            {
                return await conn.QueryAsync<RoundSeatLog>(@$"{sqlBase} WHERE {migrationSqlCondition} AND {this.startId}
                                            ORDER BY Id limit @BatchSize;", parameters);
            }
        }

        /// <summary>
        /// 取得 migration 資料筆數
        /// </summary>
        /// <param name="startId"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<int> CountAsync(long startId, DateTime endTime)
        {
            var sql = @$"SELECT COUNT(*) FROM _texas.round_seat_log WHERE
                         {migrationSqlCondition} AND {this.startId}";
            var parameters = new { StartId = startId, EndTime = endTime };
            using (var conn = new MySqlConnection(_connectString))
            {
                var query = await conn.QueryAsync<int>(sql, parameters);
                return query.FirstOrDefault();
            }
        }

        /// <summary>
        /// 取得 migration 起始 id
        /// </summary>
        /// <param name="startTime"></param>
        /// <returns></returns>
        public async Task<long> GetStartIdAsync(DateTime startTime)
        {
            var sql = @$"SELECT MIN(id) FROM _texas.round_seat_log WHERE round_end_time >= @StartTime AND gold_type = 1 AND client_uid <> 0";
            var parameters = new { StartTime = startTime };
            using (var conn = new MySqlConnection(_connectString))
            {
                var result = await conn.QueryFirstOrDefaultAsync<long?>(sql, parameters);
                return result ?? 0;
            }
        }

        public async Task<IEnumerable<RoundSeatLog>> GetListByRoundIdAsync(List<string> roundIds)
        {
            if (roundIds == null || roundIds.Count == 0)
            {
                return Enumerable.Empty<RoundSeatLog>(); // 避免執行無效 SQL 查詢
            }

            var sql = @$"{sqlBase} WHERE round_id IN @RoundIds;";
            var parameters = new { RoundIds = roundIds };
            using var conn = new MySqlConnection(_connectString);

            return await conn.QueryAsync<RoundSeatLog>(sql, parameters);
        }
    }
}