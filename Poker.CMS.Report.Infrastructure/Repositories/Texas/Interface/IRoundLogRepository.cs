namespace Poker.CMS.Report.Infrastructure.Repositories.Texas.Interface
{
    public interface IRoundLogRepository
    {
        Task<int> CountAsync(long startId, DateTime endTime);
        IEnumerable<Entities.Texas.RoundLog> GetList(List<string> roundIds);
        Task<IEnumerable<Entities.Texas.RoundLog>> GetListAsync(long startId, int batchSize, DateTime endTime);
        Task<long> GetStartIdAsync(DateTime startTime);
    }
}