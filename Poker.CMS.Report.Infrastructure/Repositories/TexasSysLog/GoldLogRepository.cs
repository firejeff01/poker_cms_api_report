using Microsoft.Extensions.Options;
using MySql.Data.MySqlClient;
using Poker.CMS.Report.Infrastructure.Repositories.TexasSysLog.Interface;
using GoldLog = Poker.CMS.Report.Infrastructure.Entities.TexasSysLog.GoldLog;
using Dapper;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Infrastructure.Repositories.TexasSysLog
{
    /// <summary>
    /// 金流異動記錄
    /// </summary>
    public class GoldLogRepository(IOptions<ConnectionStrings> config)
        : IMigrateDataRepository<GoldLog>, IGoldLogRepository
    {
        private readonly string _connectString = config.Value.MySQL.TexasSysLog;

        private const string MainTable = @"_texas_sys_log.gold_log";

        private const string SqlBase = @"SELECT
						id,
						cause,
						agent_id,
						ga_id,
						gold_add,
						gold_type,
						uid,
						gold_old,
						gold_new,
						create_time,
						uid3,
						game_id,
						server_id,
						round_id,
						error_code,
                        order_id
					FROM
						_texas_sys_log.gold_log";

        private readonly string _migrationSqlCondition = @"WHERE id >= @StartId AND create_time <= @EndTime AND del_fl = '0'";

        private readonly string _hostProfitLogMigrationCondition = @"AND error_code = 1 AND ((cause = 39 AND round_id != '') OR (cause = 40 AND gold_type = 1)) ";

        private readonly string _profitLogMigrationCondition = @"AND error_code = 1 AND ( cause in (1, 2, 40) AND gold_type = 1 ) ";

        public async Task<IEnumerable<GoldLog>> GetListAsync(long startId, int batchSize, DateTime endTime)
        {
            var parameters = new { StartId = startId, EndTime = endTime, BatchSize = batchSize };

            using (var conn = new MySqlConnection(_connectString))
            {
                return await conn.QueryAsync<GoldLog>(@$"{SqlBase} {_migrationSqlCondition}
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
            var sql = @$"SELECT COUNT(*) FROM {MainTable}
                        {_migrationSqlCondition}";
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
            var sql = @$"SELECT MIN(id) FROM {MainTable} WHERE create_time >= @StartTime AND error_code = 1";
            var parameters = new { StartTime = startTime };
            using (var conn = new MySqlConnection(_connectString))
            {
                var result = await conn.QueryFirstOrDefaultAsync<long?>(sql, parameters);
                return result ?? 0;
            }
        }

        /// <summary>
        /// 取得 HostProfitLog migration 起始 id
        /// </summary>
        /// <param name="startTime"></param>
        /// <returns></returns>
        public async Task<long> GetStartIdForHostProfitLogAsync(DateTime startTime)
        {
            var sql = @$"SELECT MIN(id) FROM {MainTable} WHERE create_time >= @StartTime AND error_code = 1
                         {_hostProfitLogMigrationCondition} ";
            var parameters = new { StartTime = startTime };
            using (var conn = new MySqlConnection(_connectString))
            {
                var result = await conn.QueryFirstOrDefaultAsync<long?>(sql, parameters);
                return result ?? 0;
            }
        }

        /// <summary>
        /// 取得 HostProfitLog migration 資料筆數
        /// </summary>
        /// <param name="startId"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<int> CountForHostProfitLogAsync(long startId, DateTime endTime)
        {
            var sql = @$"SELECT COUNT(*) FROM {MainTable}
                        {_migrationSqlCondition} {_hostProfitLogMigrationCondition}";
            var parameters = new { StartId = startId, EndTime = endTime };
            using (var conn = new MySqlConnection(_connectString))
            {
                var query = await conn.QueryAsync<int>(sql, parameters);
                return query.FirstOrDefault();
            }
        }

        public async Task<IEnumerable<GoldLog>> GetListForHostProfitLogAsync(long startId, int batchSize, DateTime endTime)
        {
            var parameters = new { StartId = startId, EndTime = endTime, BatchSize = batchSize };

            using (var conn = new MySqlConnection(_connectString))
            {
                return await conn.QueryAsync<GoldLog>(@$"{SqlBase} {_migrationSqlCondition} {_hostProfitLogMigrationCondition}
                                            ORDER BY Id limit @BatchSize;", parameters);
            }
        }

        /// <summary>
        /// 取得 ProfitLog migration 起始 id
        /// </summary>
        /// <param name="startTime"></param>
        /// <returns></returns>
        public async Task<long> GetStartIdForProfitLogAsync(DateTime startTime)
        {
            var sql = @$"SELECT MIN(id) FROM {MainTable} WHERE create_time >= @StartTime AND error_code = 1
                         {_profitLogMigrationCondition} ";
            var parameters = new { StartTime = startTime };
            using (var conn = new MySqlConnection(_connectString))
            {
                var result = await conn.QueryFirstOrDefaultAsync<long?>(sql, parameters);
                return result ?? 0;
            }
        }

        /// <summary>
        /// 取得 ProfitLog migration 資料筆數
        /// </summary>
        /// <param name="startId"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<int> CountForProfitLogAsync(long startId, DateTime endTime)
        {
            var sql = @$"SELECT COUNT(*) FROM {MainTable}
                        {_migrationSqlCondition} {_profitLogMigrationCondition}";
            var parameters = new { StartId = startId, EndTime = endTime };
            using (var conn = new MySqlConnection(_connectString))
            {
                var query = await conn.QueryAsync<int>(sql, parameters);
                return query.FirstOrDefault();
            }
        }

        public async Task<IEnumerable<GoldLog>> GetListForProfitLogAsync(long startId, int batchSize, DateTime endTime)
        {
            var sql = @$"{SqlBase} {_migrationSqlCondition} {_profitLogMigrationCondition}
                          ORDER BY Id limit @BatchSize";
            var parameters = new { StartId = startId, EndTime = endTime, BatchSize = batchSize };

            using (var conn = new MySqlConnection(_connectString))
            {
                return await conn.QueryAsync<GoldLog>(sql, parameters);
            }
        }
    }
}