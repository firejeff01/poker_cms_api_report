using RoundLog = Poker.CMS.Report.Infrastructure.Entities.MongoDB.RoundLog;

namespace Poker.CMS.Report.Domain.Services.Interface
{
    public interface IRoundLogService
    {
        Task<RoundLog> GetAsync(string roundId);
    }
}