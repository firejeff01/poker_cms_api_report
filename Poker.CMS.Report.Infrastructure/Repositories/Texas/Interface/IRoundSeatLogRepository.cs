namespace Poker.CMS.Report.Infrastructure.Repositories.Texas.Interface
{
    public interface IRoundSeatLogRepository
    {
        Task<int> CountAsync(long startId, DateTime endTime);
        Task<IEnumerable<Entities.Texas.RoundSeatLog>> GetListAsync(long startId, int batchSize, DateTime endTime);
        Task<IEnumerable<Entities.Texas.RoundSeatLog>> GetListByRoundIdAsync(List<string> roundIds);
        Task<long> GetStartIdAsync(DateTime startTime);
    }
}