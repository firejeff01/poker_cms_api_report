using Poker.CMS.Report.Infrastructure.Entities.MongoDB;

namespace Poker.CMS.Report.Infrastructure.Repositories.MongoDB.Interface
{
    public interface ICupPlayerProfitRepository
    {
        Task<List<CupPlayerProfit>> GetByTimeRangeAsync(DateTime startTime, DateTime endTime);
    }
}


