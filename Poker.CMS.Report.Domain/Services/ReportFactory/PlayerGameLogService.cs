using AutoMapper;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.Report;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Poker.CMS.Report.Domain.Services.ReportFactory.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Filter = Poker.CMS.Report.Domain.DTOs.PlayerGameLog.Filter;
using PlayerGameLog = Poker.CMS.Report.Infrastructure.Entities.MongoDB.PlayerGameLog;

// 玩家牌局跟牌局座位的彙總資料是一樣的
using SummaryData = Poker.CMS.Report.Domain.DTOs.RoundSeatLog.SummaryData;

namespace Poker.CMS.Report.Domain.Services.ReportFactory
{
    /// <summary>
    /// 玩家牌局記錄服務
    /// </summary>
    /// <param name="_mongoDb"></param>
    /// <param name="roundCountService"></param>
    /// <param name="_mapper"></param>
    /// <param name="user"></param>
    /// <param name="_agentService"></param>
    public class PlayerGameLogService
        : PlayerGameLogSummaryService
        , IReportFactory<PlayerGameLog, Filter, SummaryData>
    {
        public PlayerGameLogService(
            IMongoDbRepository mongoDb,
            IRoundCountService roundCountService,
            IMapper mapper,
            IAgentService agentService) : base(mongoDb, agentService, mapper, roundCountService)
        {
        }

        public bool CanRetrieveSummaryFromMongoDB(Filter filter)
        {
            if (filter.ClientUid != null)
                return false;

            if (!string.IsNullOrEmpty(filter.Account))
                return false;

            return true;
        }
    }
}