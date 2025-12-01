// 玩家牌局跟牌局座位的彙總資料是一樣的

using MongoDB.Driver;
using Poker.CMS.Report.Domain.DTOs.RoundSeatLog;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;

namespace Poker.CMS.Report.Domain.Services.Report.Interface
{
    public interface IPlayerGameLogSummaryService
    {
        Task<SummaryData> GetAggregatedSummaryAsync(DTOs.PlayerGameLog.Filter filter);
        FilterDefinition<PlayerGameLog> GetFilterDefinition(DTOs.PlayerGameLog.Filter filter);
        bool NeedToResetRoundCount(DTOs.PlayerGameLog.Filter filter);
    }
}