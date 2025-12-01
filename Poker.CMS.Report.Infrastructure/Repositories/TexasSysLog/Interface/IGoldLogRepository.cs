namespace Poker.CMS.Report.Infrastructure.Repositories.TexasSysLog.Interface
{
    public interface IGoldLogRepository
    {
        Task<int> CountAsync(long startId, DateTime endTime);
        Task<IEnumerable<Entities.TexasSysLog.GoldLog>> GetListAsync(long startId, int batchSize, DateTime endTime);
        Task<long> GetStartIdAsync(DateTime startTime);
        Task<long> GetStartIdForHostProfitLogAsync(DateTime startTime);
        Task<int> CountForHostProfitLogAsync(long startId, DateTime endTime);
        Task<IEnumerable<Entities.TexasSysLog.GoldLog>> GetListForHostProfitLogAsync(long startId, int batchSize, DateTime endTime);
        Task<long> GetStartIdForProfitLogAsync(DateTime startTime);
        Task<int> CountForProfitLogAsync(long startId, DateTime endTime);
        Task<IEnumerable<Entities.TexasSysLog.GoldLog>> GetListForProfitLogAsync(long startId, int batchSize, DateTime endTime);
    }
}