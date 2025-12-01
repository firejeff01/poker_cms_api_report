using Microsoft.Extensions.Options;
using MySql.Data.MySqlClient;
using Poker.CMS.Report.Infrastructure.Entities.TexasSys;
using Poker.CMS.Report.Infrastructure.Repositories.TexasSys.Interface;
using Dapper;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Infrastructure.Repositories.TexasSys
{
    public class GameRepository : IGameRepository
    {
        private string _connectString;
        public GameRepository(IOptions<ConnectionStrings> config)
        {
            _connectString = config.Value.MySQL.TexasSys;
        }

        public IEnumerable<Game> GetList()
        {
            using (var conn = new MySqlConnection(_connectString))
            {
                return conn.Query<Game>(@$"SELECT server_id, server_name, server_nickname FROM _texas_sys._game_list WHERE game_id = 1 ");
            }
        }
    }
}
