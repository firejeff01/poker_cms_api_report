using Poker.CMS.Report.Infrastructure.Entities.TexasSysLog;

namespace Poker.CMS.Report.Infrastructure.Repositories.TexasSysLog.Interface
{
    public interface IDepositLogRepository
    {
        Task<int> CountAsync(long startId, DateTime endTime);
        Task<IEnumerable<DepositLog>> GetListAsync(long startId, int batchSize, DateTime endTime);
        Task<long> GetStartIdAsync(DateTime startTime);
    }
}