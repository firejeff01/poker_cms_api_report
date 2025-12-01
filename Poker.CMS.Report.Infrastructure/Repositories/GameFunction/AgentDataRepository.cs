using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using MySql.Data.MySqlClient;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.GameFunction.Interface;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Infrastructure.Repositories.GameFunction
{
    public class AgentDataRepository : IAgentDataRepository
    {
        private readonly string _connectString;

        public AgentDataRepository(IConfiguration configuration, IOptions<ConnectionStrings> config)
        {
            _connectString = config.Value.MySQL.GameFunction;
        }

        public IEnumerable<AgentMargin> GetList()
        {
            using (var conn = new MySqlConnection(_connectString))
            {
                return conn.Query<AgentMargin>(@$"SELECT
                    AD.agent_id AS pk,
                    AD.deposit AS margin
                FROM _agent_data AS AD
               ORDER BY AD.agent_id;");
            }
        }
    }
}
