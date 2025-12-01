using ShopEarnings = Poker.CMS.Report.Infrastructure.Entities.TexasEarnings.ShopEarnings;

namespace Poker.CMS.Report.Infrastructure.Repositories.Texas.Interface
{
    public interface IShopEarningRepository
    {
        Task<int> CountAsync(long startId, DateTime endTime);
        Task<IEnumerable<ShopEarnings>> GetListAsync(long startId, int batchSize, DateTime endTime);
        Task<long> GetStartIdAsync(DateTime startTime);
    }
}
