using Poker.CMS.Report.Infrastructure.Entities.MongoDB;

namespace Poker.CMS.Report.Domain.Services.Report.Interface
{
    public interface IRoundSeatLogService
    {
        Task UpdateRoundCountFromDateAsync(DateTime startDateTime);

        Task UpdatePlayerGameLogFromDateAsync(DateTime startDateTime);

        Task UpdatePlayerGameLogHourlySummaryAsync();

        Task UpdateRoundHourlySummaryAsync();

        Task UpdateRoundDailySummaryAsync();

        Task<IEnumerable<RoundSeatLog>> GetByRoundIdAsync(string roundId);
    }
}