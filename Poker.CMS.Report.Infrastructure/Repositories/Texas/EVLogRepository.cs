using Dapper;
using Microsoft.Extensions.Options;
using MySql.Data.MySqlClient;
using Poker.CMS.Report.Infrastructure.Entities.Texas;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Texas.Interface;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Infrastructure.Repositories.Texas
{
    public class EVLogRepository : IMigrateDataRepository<EVLog>, IEVLogRepository
    {
        private string _connectString;

        private const string MainTable = @"_texas.ev_log";

        private readonly string sqlBase = @"SELECT
						id,
						table_id,
						ga_id,
						agent_id,
						uid,
						round_id,
						all_pots,
						round_type,
						hand_card,
						board_card,
						pots_all_gold,
						ev_gold,
						ev_earnings,
						win_rate,
						is_buy,
						is_win,
						get_pots,
						ev_time,
						round_start_time,
						round_end_time
					FROM
						_texas.ev_log";

        private readonly string startId = @"id >= @StartId ";

        private readonly string migrationSqlCondition = "WHERE ev_time <= @EndTime";

        public EVLogRepository(IOptions<ConnectionStrings> config)
        {
            _connectString = config.Value.MySQL.Texas;
        }

        /// <summary>
        /// 取得 migration 起始 id
        /// </summary>
        /// <param name="startTime"></param>
        /// <returns></returns>
        public async Task<long> GetStartIdAsync(DateTime startTime)
        {
            var sql = @$"SELECT MIN(id) FROM {MainTable} WHERE ev_time >= @StartTime";
            var parameters = new { StartTime = startTime };
            using (var conn = new MySqlConnection(_connectString))
            {
                var result = await conn.QueryFirstOrDefaultAsync<long?>(sql, parameters);
                return result ?? 0;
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
            var sql = @$"SELECT COUNT(*) FROM {MainTable} {migrationSqlCondition} AND {this.startId}";
            var parameters = new { StartId = startId, EndTime = endTime };
            using (var conn = new MySqlConnection(_connectString))
            {
                var query = await conn.QueryAsync<int>(sql, parameters);
                return query.FirstOrDefault();
            }
        }

        public async Task<IEnumerable<EVLog>> GetListAsync(long startId, int batchSize, DateTime endTime)
        {
            var sql = @$"{sqlBase} {migrationSqlCondition} AND {this.startId} ORDER BY Id limit @BatchSize;";
            var parameters = new { StartId = startId, EndTime = endTime, BatchSize = batchSize };
            using (var conn = new MySqlConnection(_connectString))
            {
                return await conn.QueryAsync<EVLog>(sql, parameters);
            }
        }
    }
}
