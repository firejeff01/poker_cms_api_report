using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Shared.Settings;
using Entity = Poker.CMS.Report.Infrastructure.Entities;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    /// <summary>
    /// Migrate Agent Earnings Service
    /// </summary>
    /// <param name="mongoDb"></param>
    /// <param name="repo"></param>
    /// <param name="mapper"></param>
    /// <param name="settings"></param>
    /// <param name="baseService"></param>
    public class MigrateAgentEarningsService(
        IMongoDbRepository mongoDb,
        IMigrateDataRepository<Entity.TexasEarnings.AgentEarnings> repo,
        IMapper mapper,
        IOptions<AppSettings> settings,
        IMigrateAgentProfitBaseService baseService
        ) : IMigrateDataProviderEndTime<AgentProfitOld>
    {
        private readonly DateTime migrationDefaultStartTime = ((QueryDateMode)Enum.Parse(typeof(QueryDateMode), settings.Value.Migration.DefaultStartTime)).GetStartTime();

        /// <summary>
        /// Get the start id for migration
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetStartIdAsync()
        {
            var startId = mongoDb.GetCollection<AgentProfitOld>().AsQueryable()
            .Where(x => x.Source == (int)AgentProfitSource.AgentEarning).OrderByDescending(x => x.Pk).Select(x => x.Pk).FirstOrDefault();

            if (startId > 0)
            {
                startId++;
                return startId;
            }

            return await repo.GetStartIdAsync(migrationDefaultStartTime);
        }

        /// <summary>
        /// Get the list of data for migration
        /// </summary>
        /// <param name="startId"></param>
        /// <param name="batchSize"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<IEnumerable<AgentProfitOld>> GetBatchListAsync(long startId, int batchSize, DateTime endTime)
        {
            var agentEarnings = await repo.GetListAsync(startId, batchSize, endTime);
            var agentProfit = mapper.Map<List<AgentProfitOld>>(agentEarnings);
            return baseService.SetMigrateExtraInfo(agentProfit);
        }

        /// <summary>
        /// 取得資料筆數
        /// </summary>
        /// <param name="startId"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<int> GetTotalCountAsync(long startId, DateTime endTime)
        {
            return await repo.CountAsync(startId, endTime);
        }
    }
}