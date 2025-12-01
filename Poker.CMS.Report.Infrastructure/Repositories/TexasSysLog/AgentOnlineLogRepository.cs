using Microsoft.Extensions.Options;
using MySql.Data.MySqlClient;
using Poker.CMS.Report.Infrastructure.Repositories.TexasSysLog.Interface;
using Dapper;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Infrastructure.Repositories.TexasSysLog
{
    public class AgentOnlineLogRepository : IMigrateDataRepository<AgentOnlineLog>, IAgentOnlineLogRepository
    {
        private string _connectString;

        private const string MainTable = @"_texas_sys_log.agent_online_log";

        private const string SqlBase = @"SELECT
						CAST(DATE_FORMAT(create_time, '%Y%m%d%H%i%s') AS UNSIGNED) AS pk,
						server_id,
						ga_id,
						agent_id,
						ppl_num,
						play_ppl_num,
						create_time
					FROM
						_texas_sys_log.agent_online_log
					WHERE
						rule_id < 0
					  AND ga_id > 0
					  AND agent_id > 0";

        private readonly string _baseSqlCondition = @"WHERE rule_id < 0 AND ga_id > 0 AND agent_id > 0";

        private readonly string _migrationSqlCondition = @"AND create_time >= @StartTime AND create_time <= @EndTime";

        public AgentOnlineLogRepository(IOptions<ConnectionStrings> config)
        {
            _connectString = config.Value.MySQL.TexasSysLog;
        }

        /// <summary>
        /// 取得 migration 起始 id
        /// </summary>
        /// <param name="startTime"></param>
        /// <returns></returns>
        public async Task<long> GetStartIdAsync(DateTime startTime)
        {
            var sql = @$"SELECT create_time FROM {MainTable} {_baseSqlCondition} 
                        AND create_time >= @StartTime
                        ORDER BY create_time LIMIT 1";
            var parameters = new { StartTime = startTime.ToLocalTime() };
            using (var conn = new MySqlConnection(_connectString))
            {
                var query = await conn.QueryAsync<DateTime>(sql, parameters);
                var createTime = query.FirstOrDefault();
                if (createTime != default)
                {
                    return createTime.ToUniversalTime().Ticks;
                }

                return 0;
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
            var sql = @$"SELECT COUNT(*) FROM {MainTable} {_baseSqlCondition} {_migrationSqlCondition}";
            var startTime = DateTime.ParseExact(startId.ToString(), "yyyyMMddHHmmss", null);
            var parameters = new { StartTime = startTime, EndTime = endTime };
            using (var conn = new MySqlConnection(_connectString))
            {
                var query = await conn.QueryAsync<int>(sql, parameters);
                return query.FirstOrDefault();
            }
        }

        public async Task<IEnumerable<AgentOnlineLog>> GetListAsync(long startId, int batchSize, DateTime endTime)
        {
            var sql = @$"{SqlBase} {_migrationSqlCondition} ORDER BY create_time limit @BatchSize;";
            var startTime = DateTime.ParseExact(startId.ToString(), "yyyyMMddHHmmss", null);
            var parameters = new { StartTime = startTime, EndTime = endTime, BatchSize = batchSize };
            using (var conn = new MySqlConnection(_connectString))
            {
                return await conn.QueryAsync<AgentOnlineLog>(sql, parameters);
            }
        }
    }
}
