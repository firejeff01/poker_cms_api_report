using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.TexasEarnings.Interface;
using Poker.CMS.Report.Shared.Settings;
using Entity = Poker.CMS.Report.Infrastructure.Entities;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    /// <summary>
    /// Service for agent earnings
    /// </summary>
    public class MigrateEVEarningsOldService(
        IMongoDbRepository mongoDb,
        ISystemEVEraningsRepository repo,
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
            var startId = await mongoDb.GetCollection<AgentProfitOld>().AsQueryable()
            .Where(x => x.Source == (int)AgentProfitSource.EvEarning).OrderByDescending(x => x.Pk).Select(x => x.Pk).FirstOrDefaultAsync();

            if (startId > 0)
            {
                startId++;
                return startId;
            }

            startId = await repo.GetStartIdAsync(migrationDefaultStartTime);

            return startId;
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
            var evEarnings = await repo.GetListAsync(startId, batchSize, endTime);
            var agentProfit = mapper.Map<List<AgentProfitOld>>(evEarnings);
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