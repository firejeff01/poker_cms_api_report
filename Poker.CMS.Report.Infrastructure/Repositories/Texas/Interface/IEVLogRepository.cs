using Poker.CMS.Report.Infrastructure.Entities.Texas;

namespace Poker.CMS.Report.Infrastructure.Repositories.Texas.Interface
{
    public interface IEVLogRepository
    {
        Task<int> CountAsync(long startId, DateTime endTime);
        Task<IEnumerable<EVLog>> GetListAsync(long startId, int batchSize, DateTime endTime);
        Task<long> GetStartIdAsync(DateTime startTime);
    }
}
