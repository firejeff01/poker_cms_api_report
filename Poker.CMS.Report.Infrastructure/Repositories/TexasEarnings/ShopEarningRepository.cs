using Dapper;
using Microsoft.Extensions.Options;
using MySql.Data.MySqlClient;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Texas.Interface;
using Poker.CMS.Report.Shared.Settings;
using ShopEarnings = Poker.CMS.Report.Infrastructure.Entities.TexasEarnings.ShopEarnings;

namespace Poker.CMS.Report.Infrastructure.Repositories.TexasEarnings
{
    public class ShopEarningRepository(IOptions<ConnectionStrings> config) : IMigrateDataRepository<ShopEarnings>, IShopEarningRepository
    {
        private string _connectString = config.Value.MySQL.TexasEarnings;

        private readonly string MainTable = @"_texas_earnings.shop_earnings";

        private readonly string sqlBase = @"SELECT 
                                            id,
                                            order_id,
                                            ga_id,
                                            agent_id,
                                            uid,
                                            product_id,
                                            product_name,
                                            gold,
                                            system_split,
                                            system_split_gold,
                                            ga_split,
                                            ga_split_gold,
                                            agent_split,
                                            agent_split_gold,
                                            create_time,
                                            cms_ga_shop_split,
                                            cms_agent_shop_split FROM _texas_earnings.shop_earnings";

        private readonly string migrationSqlCondition = @"WHERE id >= @StartId AND create_time <= @EndTime";

        /// <summary>
        /// 取得 migration 起始 id
        /// </summary>
        /// <param name="startTime"></param>
        /// <returns></returns>
        public async Task<long> GetStartIdAsync(DateTime startTime)
        {
            startTime = DateTime.Now.AddMonths(-2);
            var sql = @$"SELECT MIN(id) FROM {MainTable} WHERE create_time >= @StartTime";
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
            var sql = @$"SELECT COUNT(*) FROM {MainTable} {migrationSqlCondition}";
            var parameters = new { StartId = startId, EndTime = endTime };
            using (var conn = new MySqlConnection(_connectString))
            {
                var query = await conn.QueryAsync<int>(sql, parameters);
                return query.FirstOrDefault();
            }
        }

        public async Task<IEnumerable<ShopEarnings>> GetListAsync(long startId, int batchSize, DateTime endTime)
        {
            var sql = @$"{sqlBase} {migrationSqlCondition} ORDER BY Id limit @BatchSize;";
            var parameters = new { StartId = startId, EndTime = endTime, BatchSize = batchSize };

            using (var conn = new MySqlConnection(_connectString))
            {
                return await conn.QueryAsync<ShopEarnings>(sql, parameters);
            }
        }
    }
}
