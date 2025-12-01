using Dapper;
using Microsoft.Extensions.Options;
using MySql.Data.MySqlClient;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Texas.Interface;
using Poker.CMS.Report.Shared.Settings;
using RoundLog = Poker.CMS.Report.Infrastructure.Entities.Texas.RoundLog;

namespace Poker.CMS.Report.Infrastructure.Repositories.Texas
{
    public class RoundLogRepository(IOptions<ConnectionStrings> config) : IMigrateDataRepository<RoundLog>, IRoundLogRepository
    {
        private string _connectString = config.Value.MySQL.Texas;

        private readonly string _sqlBase = @"SELECT id,
                                                round_id,
                                                server_id,
                                                table_id,
                                                table_create_time,
                                                rule_id,
                                                max_seat,
                                                sea_type,
                                                is_public,
                                                master_uid,
                                                AF,
                                                gold_type,
                                                ante_gold,
                                                sb_gold,
                                                bb_gold,
                                                dealer_seat,
                                                sb_seat,
                                                bb_seat,
                                                pots_all_gold,
                                                pots_gold,
                                                board_card_0,
                                                board_card_1,
                                                board_card_2,
                                                round_start_time,
                                                round_end_time,
                                                details,
                                                rake,
                                                rake_gold - master_split_gold AS rake_gold,
                                                ev_gold,
                                                all_dealt_time,
                                                ev_buy_count,
                                                ev_suck_out_count,
                                                game_log_0,
                                                game_log_1,
                                                game_log_2,
                                                game_log_3,
                                                game_log_4,
                                                winner_nickname,
                                                max_card_type,
                                                max_card_score,
                                                master_split,
                                                master_split_gold,
                                                system_split_gold,
                                                max_rake_gold,
                                                max_rake_gold4 FROM _texas.round_log";

        private readonly string _migrationSqlCondition = @"WHERE id >= @StartId AND round_end_time <= @EndTime";

        public async Task<IEnumerable<RoundLog>> GetListAsync(long startId, int batchSize, DateTime endTime)
        {
            var parameters = new { StartId = startId, EndTime = endTime, BatchSize = batchSize };
            using (var conn = new MySqlConnection(_connectString))
            {
                return await conn.QueryAsync<RoundLog>(@$"{_sqlBase} {_migrationSqlCondition}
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
            var sql = @$"SELECT COUNT(*) FROM _texas.round_log
                        {_migrationSqlCondition}";
            var parameters = new { StartId = startId, EndTime = endTime };
            using (var conn = new MySqlConnection(_connectString))
            {
                var result = await conn.QueryFirstOrDefaultAsync<int?>(sql, parameters);
                return result ?? 0;
            }
        }

        /// <summary>
        /// 取得 migration 起始 id
        /// </summary>
        /// <param name="startTime"></param>
        /// <returns></returns>
        public async Task<long> GetStartIdAsync(DateTime startTime)
        {
            var sql = @$"SELECT MIN(id) FROM _texas.round_log WHERE round_end_time >= @StartTime";
            var parameters = new { StartTime = startTime };
            using (var conn = new MySqlConnection(_connectString))
            {
                var query = await conn.QueryAsync<long>(sql, parameters);
                return query.FirstOrDefault();
            }
        }

        public IEnumerable<RoundLog> GetList(List<string> roundIds)
        {
            if (roundIds == null || roundIds.Count == 0)
            {
                return Enumerable.Empty<RoundLog>(); // 避免執行無效 SQL 查詢
            }

            var sql = @$"{_sqlBase}
                WHERE round_id IN @RoundIds;";
            using var conn = new MySqlConnection(_connectString);
            var parameters = new { RoundIds = roundIds };

            return conn.Query<RoundLog>(sql, parameters);
        }
    }
}