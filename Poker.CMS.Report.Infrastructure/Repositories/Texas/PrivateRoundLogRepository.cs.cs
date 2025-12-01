using Dapper;
using Microsoft.Extensions.Options;
using MySql.Data.MySqlClient;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Report.Infrastructure.Entities.Texas;
using Poker.CMS.Report.Infrastructure.Repositories.Texas.Interface;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Infrastructure.Repositories.Texas
{
    public class PrivateRoundLogRepository : IPrivateRoundLogRepository
    {
        private string _connectString;

        public PrivateRoundLogRepository(IOptions<ConnectionStrings> config)
        {
            _connectString = config.Value.MySQL.Texas;
        }

        public IEnumerable<PrivateRoundLog> GetList(string latestTime, int batchSize)
        {
            using (var conn = new MySqlConnection(_connectString))
            {
                return conn.Query<PrivateRoundLog>(@$"SELECT 
                      PR.*
                 FROM _texas.private_round_log AS PR
                WHERE PR.round_end_time > '{latestTime}'
                ORDER BY PR.round_end_time limit {batchSize};");
            }
        }

        public IEnumerable<PrivateRoundLog> GetListByRoundId(List<string> roundIds)
        {
            var aMonthAgo = DateTime.Today.StartOfLastMonth().ToString("yyyy-MM-dd HH:mm:ss");
            using (var conn = new MySqlConnection(_connectString))
            {
                var query = @$"SELECT PR.round_id, PR.table_id, PR.master_split, PR.rake_gold
                FROM _texas.private_round_log AS PR
                WHERE PR.round_id IN @RoundIds
                AND PR.round_end_time >= @Start";

                return conn.Query<PrivateRoundLog>(query, new { RoundIds = roundIds, Start = aMonthAgo });
            }
        }
    }
}
