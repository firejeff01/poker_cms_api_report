using Poker.CMS.Report.Infrastructure.Entities.MongoDB;

namespace Poker.CMS.Report.Infrastructure.Repositories.MongoDB.Interface
{
    public interface ICupAgentProfitRepository
    {
        Task<List<CupAgentProfit>> GetByTimeRangeAsync(DateTime startTime, DateTime endTime);
    }
}


