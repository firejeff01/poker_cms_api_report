using Poker.CMS.Report.Infrastructure.Entities.MongoDB;

namespace Poker.CMS.Report.Infrastructure.Repositories.TexasSysLog.Interface
{
    public interface IAgentOnlineLogRepository
    {
        Task<int> CountAsync(long startId, DateTime endTime);
        Task<IEnumerable<AgentOnlineLog>> GetListAsync(long startId, int batchSize, DateTime endTime);
        Task<long> GetStartIdAsync(DateTime startTime);
    }
}
