using Dapper;
using Microsoft.Extensions.Options;
using MySql.Data.MySqlClient;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.TexasEarnings.Interface;
using Poker.CMS.Report.Shared.Settings;
using SystemEVEarnings = Poker.CMS.Report.Infrastructure.Entities.TexasEarnings.SystemEVEarnings;

namespace Poker.CMS.Report.Infrastructure.Repositories.TexasEarnings
{
    public class SystemEVEraningsRepository(IOptions<ConnectionStrings> config) : IMigrateDataRepository<SystemEVEarnings>, ISystemEVEraningsRepository
    {
        private string _connectString = config.Value.MySQL.TexasEarnings;
        private readonly string sqlBase = @"SELECT 
                                            id,
                                            server_id,
                                            round_id,
                                            table_id,
                                            ev_ga_id,
                                            ev_agent_id,
                                            ev_uid,
                                            agent_deposit,
                                            gold_type,
                                            ev_all_gold,
                                            ev_service_fee,
                                            ga_ev_split,
                                            agent_ev_split,
                                            system_split_gold,
                                            ga_split_gold,
                                            agent_split_gold,
                                            round_end_time,
                                            cms_ga_ev_split,
                                            cms_agent_ev_split FROM _texas_earnings.system_ev_earnings";

        private readonly string migrationSqlCondition
        = @"WHERE id >= @StartId AND round_end_time <= @EndTime AND agent_split_gold <> 0 AND gold_type = 1";

        public async Task<IEnumerable<SystemEVEarnings>> GetListAsync(long startId, int batchSize, DateTime endTime)
        {
            var parameters = new { StartId = startId, EndTime = endTime, BatchSize = batchSize };
            using (var conn = new MySqlConnection(_connectString))
            {
                return await conn.QueryAsync<SystemEVEarnings>(@$"{sqlBase} {migrationSqlCondition}                                                              
                    ORDER BY id
                    LIMIT @BatchSize;", parameters);
            }
        }

        public IEnumerable<SystemEVEarnings> GetListById(List<long> ids)
        {
            var parameters = new { Ids = ids };
            using (var conn = new MySqlConnection(_connectString))
            {
                return conn.Query<SystemEVEarnings>($"{sqlBase} WHERE id IN @Ids;", parameters);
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
            var sql = @$"SELECT COUNT(*) FROM _texas_earnings.system_ev_earnings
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
            var sql = @$"SELECT MIN(id) FROM _texas_earnings.system_ev_earnings
                        WHERE agent_split_gold <> 0 AND gold_type = 1 AND round_end_time >= @StartTime";
            var parameters = new { StartTime = startTime };
            using (var conn = new MySqlConnection(_connectString))
            {
                var result = await conn.QueryFirstOrDefaultAsync<long?>(sql, parameters);
                return result ?? 0;
            }
        }
    }
}
