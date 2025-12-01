using Dapper;
using Microsoft.Extensions.Options;
using MySql.Data.MySqlClient;
using Poker.CMS.Report.Infrastructure.Entities.TexasSys;
using Poker.CMS.Report.Infrastructure.Repositories.TexasSys.Interface;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Infrastructure.Repositories.TexasSys
{
    public class AccountRepository : IAccountRepository
    {
        private string _connectString;
        private readonly string sqlBase = @"SELECT uid,
                                    client_uid,
                                    ga_id,
                                    agent_id,
                                    uid3,
                                    account AS client_account,
                                    nickname,
                                    password,
                                    create_time,
                                    last_update_time,
                                    gm_fl,
                                    email,
                                    gold_0,
                                    gold_1,
                                    gold_2,
                                    gold_3,
                                    gold_4,
                                    gold_5,
                                    gold_6,
                                    gold_7,
                                    gold_8,
                                    gold_9,
                                    is_rsir,
                                    country_code,
                                    area_code,
                                    local_phone_number,
                                    del_fl,
                                    freeze_time,
                                    ip,
                                    head_sd,
                                    machine_code,
                                    client_ver,
                                    last_get_free_gold_time,
                                    free_gold_count,
                                    last_login_time,
                                    last_logout_time,
                                    client_os,
                                    run_type,
                                    lang,
                                    special_fl,
                                    rsir_game_id,
                                    rsir_server_id,
                                    rsir_table_rule,
                                    rsir_start_hour,
                                    rsir_end_hour,
                                    rsir_water_level_dec FROM _texas_sys.`account`";

        public AccountRepository(IOptions<ConnectionStrings> config)
        {
            _connectString = config.Value.MySQL.TexasSys;
        }

        public IEnumerable<Account> GetList()
        {
            using (var conn = new MySqlConnection(_connectString))
            {
                return conn.Query<Account>(@$"{sqlBase};");
            }
        }

        public IEnumerable<Account> GetListByUid(List<long> uids)
        {
            if (uids == null || uids.Count == 0)
            {
                return Enumerable.Empty<Account>(); // 避免執行無效 SQL 查詢
            }

            using (var conn = new MySqlConnection(_connectString))
            {
                var sql = @$"{sqlBase} WHERE uid in @Uids;";
                var parameters = new { Uids = uids };
                return conn.Query<Account>(sql, parameters);
            }
        }


        public IEnumerable<Account> GetListByClientUid(List<long> uids)
        {
            if (uids == null || uids.Count == 0)
            {
                return Enumerable.Empty<Account>(); // 避免執行無效 SQL 查詢
            }

            using (var conn = new MySqlConnection(_connectString))
            {
                var sql = @$"{sqlBase} WHERE client_uid in @Uids;";
                var parameters = new { Uids = uids };
                return conn.Query<Account>(sql, parameters);
            }
        }

        public async Task<IEnumerable<Account>> GetListAsync()
        {
            using (var conn = new MySqlConnection(_connectString))
            {
                return await conn.QueryAsync<Account>(@$"{sqlBase}");
            }
        }

        public IEnumerable<Account> GetAlivePlayers()
        {
            using (var conn = new MySqlConnection(_connectString))
            {
                return conn.Query<Account>(@$"{sqlBase} WHERE del_fl = 0 AND is_rsir = 0;");
            }
        }
    }
}
