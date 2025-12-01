using Microsoft.Extensions.Options;
using MySql.Data.MySqlClient;
using Poker.CMS.Report.Infrastructure.Repositories.TexasSysLog.Interface;
using DepositLog = Poker.CMS.Report.Infrastructure.Entities.TexasSysLog.DepositLog;
using Dapper;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Infrastructure.Repositories.TexasSysLog
{
    /// <summary>
    /// 保證金異動記錄 Repository
    /// </summary>
    public class DepositLogRepository : IMigrateDataRepository<DepositLog>,  IDepositLogRepository
    {
        private readonly string _connectString;

        private const string MainTable = @"_texas_sys_log.deposit_log";

        private const string SqlBase = @"SELECT
						id,
                        agent_id,
                        uid,
                        old_deposit,
                        add_deposit,
                        new_deposit,
                        cause,
                        create_time,
                        create_ms,
                        round_id
					FROM
						_texas_sys_log.deposit_log";
        private readonly string _migrationSqlCondition = @"WHERE id >= @StartId AND create_time <= @EndTime";

        public DepositLogRepository(IOptions<ConnectionStrings> config)
        {
            _connectString = config.Value.MySQL.TexasSysLog;
        }

        public async Task<IEnumerable<DepositLog>> GetListAsync(long startId, int batchSize, DateTime endTime)
        {
            var parameters = new { StartId = startId, EndTime = endTime, BatchSize = batchSize };

            using (var conn = new MySqlConnection(_connectString))
            {
                return await conn.QueryAsync<DepositLog>(@$"{SqlBase} {_migrationSqlCondition}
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
            var sql = @$"SELECT MIN(id) FROM {MainTable} WHERE create_time >= @StartTime";
            var parameters = new { StartTime = startTime };
            using (var conn = new MySqlConnection(_connectString))
            {
                var result = await conn.QueryFirstOrDefaultAsync<long?>(sql, parameters);
                return result ?? 0;
            }
        }
    }
}