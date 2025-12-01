using Dapper;
using Microsoft.Extensions.Options;
using MySql.Data.MySqlClient;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.TexasEarnings.Interface;
using Poker.CMS.Report.Shared.Settings;
using AgentEarnings = Poker.CMS.Report.Infrastructure.Entities.TexasEarnings.AgentEarnings;

namespace Poker.CMS.Report.Infrastructure.Repositories.TexasEarnings
{
    public class AgentEarningRepository : IMigrateDataRepository<AgentEarnings>, IAgentEarningRepository
    {
        private string _connectString;

        private readonly string sqlBase = @"
                    SELECT
                        id,
                        server_id,
                        round_id,
                        table_id,
                        gold_type,
                        pots_all_gold,
                        rake,
                        all_rake_gold,
                        master_uid,
                        master_split,
                        master_split_gold,
                        sub_total,
                        ga_id,
                        agent_id,
                        agent_contribution_gold,
                        agent_contribution,
                        agent_rake_gold,
                        agent_split,
                        agent_split_gold,
                        ga_split,
                        ga_split_gold,
                        create_time,
                        cms_ga_gold_split,
                        cms_agent_gold_split
                    FROM agent_earnings";

        private readonly string migrationSqlCondition
            = @"WHERE id >= @StartId AND create_time <= @EndTime AND gold_type = 1";

        public AgentEarningRepository(IOptions<ConnectionStrings> config)
        {
            _connectString = config.Value.MySQL.TexasEarnings;
        }

        /// <summary>
        /// Get the list of data for migration
        /// </summary>
        /// <param name="startId">起始id</param>
        /// <param name="batchSize">批次資料筆數</param>
        /// <param name="migrateEndTime">搬到這個時間的資料為止</param>
        /// <returns></returns>
        public async Task<IEnumerable<AgentEarnings>> GetListAsync(long startId, int batchSize, DateTime endTime)
        {
            var parameters = new { StartId = startId, EndTime = endTime, BatchSize = batchSize };
            using (var conn = new MySqlConnection(_connectString))
            {
                return await conn.QueryAsync<AgentEarnings>(@$"{sqlBase} {migrationSqlCondition}
				ORDER BY id LIMIT @BatchSize;", parameters);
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
            var sql = @$"SELECT COUNT(*) FROM agent_earnings
                        {migrationSqlCondition}";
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
            var sql = @$"SELECT MIN(id) FROM agent_earnings
                        WHERE create_time >= @StartTime AND gold_type = 1";
            var parameters = new { StartTime = startTime };
            using (var conn = new MySqlConnection(_connectString))
            {
                var result = await conn.QueryFirstOrDefaultAsync<long?>(sql, parameters);
                return result ?? 0;
            }
        }
    }
}