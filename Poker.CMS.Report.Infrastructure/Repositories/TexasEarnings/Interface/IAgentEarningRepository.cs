namespace Poker.CMS.Report.Infrastructure.Repositories.TexasEarnings.Interface
{
    public interface IAgentEarningRepository
    {
        Task<int> CountAsync(long startId, DateTime endTime);
        Task<IEnumerable<Entities.TexasEarnings.AgentEarnings>> GetListAsync(long startId, int batchSize, DateTime endTime);
        Task<long> GetStartIdAsync(DateTime startTime);
    }
}