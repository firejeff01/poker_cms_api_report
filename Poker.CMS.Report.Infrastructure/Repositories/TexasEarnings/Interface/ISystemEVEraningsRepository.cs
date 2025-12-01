using Poker.CMS.Report.Infrastructure.Entities.TexasEarnings;

namespace Poker.CMS.Report.Infrastructure.Repositories.TexasEarnings.Interface
{
    public interface ISystemEVEraningsRepository
    {
        Task<int> CountAsync(long startId, DateTime endTime);
        Task<IEnumerable<SystemEVEarnings>> GetListAsync(long startId, int batchSize, DateTime endTime);
        IEnumerable<SystemEVEarnings> GetListById(List<long> ids);
        Task<long> GetStartIdAsync(DateTime startTime);
    }
}