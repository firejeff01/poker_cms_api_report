using Poker.CMS.Report.Infrastructure.Entities.TexasShop;

namespace Poker.CMS.Report.Infrastructure.Repositories.TexasShop.Interface
{
    public interface IProductListRepository
    {
        IEnumerable<ProductList> GetList();
    }
}
