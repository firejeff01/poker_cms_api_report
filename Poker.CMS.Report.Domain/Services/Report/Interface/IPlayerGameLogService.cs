using Poker.CMS.Report.Domain.DTOs.PlayerGameLog;

namespace Poker.CMS.Report.Domain.Services.Report.Interface
{
    public interface IPlayerGameLogService
    {
        bool CanRetrieveSummaryFromMongoDB(Filter filter);
    }
}