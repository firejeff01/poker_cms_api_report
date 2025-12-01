using Dapper;
using Microsoft.Extensions.Options;
using MySql.Data.MySqlClient;
using Poker.CMS.Report.Infrastructure.Entities.Texas;
using Poker.CMS.Report.Infrastructure.Repositories.Texas.Interface;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Infrastructure.Repositories.Texas
{
    public class TableRuleRepository : ITableRuleRepository
    {
        private string _connectString;

        public TableRuleRepository(IOptions<ConnectionStrings> config)
        {
            _connectString = config.Value.MySQL.Texas;
        }

        public IEnumerable<TableRule> GetList()
        {
            using (var conn = new MySqlConnection(_connectString))
            {
                return conn.Query<TableRule>(@$"SELECT TR.*
                FROM _texas._table_rule AS TR;");
            }
        }
    }
}
