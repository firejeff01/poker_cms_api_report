using Dapper;
using Microsoft.Extensions.Options;
using MySql.Data.MySqlClient;
using Poker.CMS.Report.Infrastructure.Entities.TexasShop;
using Poker.CMS.Report.Infrastructure.Repositories.TexasShop.Interface;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Infrastructure.Repositories.TexasShop
{
    public class ProductListRepository : IProductListRepository
    {
        private string _connectString;

        private const string MainTable = @"_texas_shop2._product_list";

        private readonly string sqlBase = @"SELECT *
					FROM _texas_shop2._product_list";

        public ProductListRepository(IOptions<ConnectionStrings> config)
        {
            _connectString = config.Value.MySQL.TexasShop;
        }

        public IEnumerable<ProductList> GetList()
        {
            using (var conn = new MySqlConnection(_connectString))
            {
                return conn.Query<ProductList>(sqlBase);
            }
        }
    }
}
