namespace Poker.CMS.Report.Infrastructure.Repositories.Interface
{
    public interface IMigrateDataRepository<TDbEntity>
    {
        Task<long> GetStartIdAsync(DateTime startTime);

        Task<int> CountAsync(long startId, DateTime endTime);

        Task<IEnumerable<TDbEntity>> GetListAsync(long startId, int batchSize, DateTime endTime);
    }
}
