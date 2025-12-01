using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.TexasSysLog.Interface;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    public class MigrateAgentOnlineLogService : IMigrateDataProviderEndTime<AgentOnlineLog>
    {        
        private readonly IAgentOnlineLogRepository _agentOnlineLogRepo;
        private readonly IMongoDbRepository _mongoDb;
        private readonly IMapper _mapper;
        private readonly DateTime _migrationDefaultStartTime;

        public MigrateAgentOnlineLogService(
            IAgentOnlineLogRepository agentOnlineLogRepo,
            IMongoDbRepository mongoDb,
            IMapper mapper,
            IOptions<AppSettings> settings)
        {
            _agentOnlineLogRepo = agentOnlineLogRepo;
            _mongoDb = mongoDb;
            _mapper = mapper;
            _migrationDefaultStartTime = ((QueryDateMode)Enum.Parse(typeof(QueryDateMode), settings.Value.Migration.DefaultStartTime)).GetStartTime();
        }

        public async Task<long> GetStartIdAsync()
        {
            var collection = _mongoDb.GetCollection<AgentOnlineLog>();

            var pipeline = new[]
            {
                new BsonDocument("$sort", new BsonDocument("create_time", -1)),
                new BsonDocument("$limit", 1)
            };

            var result = await collection.Aggregate<BsonDocument>(pipeline).FirstOrDefaultAsync();

            if (result == null)
                return long.Parse(_migrationDefaultStartTime.ToString("yyyyMMddHHmmss"));

            long startId = (long)(result["pk"] ?? 0);

            startId++;
            return startId;
        }

        public async Task<int> GetTotalCountAsync(long startId, DateTime endTime)
        {
            return await _agentOnlineLogRepo.CountAsync(startId, endTime);
        }

        public async Task<IEnumerable<AgentOnlineLog>> GetBatchListAsync(long startId, int batchSize, DateTime endTime)
        {
            return _mapper.Map<IEnumerable<AgentOnlineLog>>(await _agentOnlineLogRepo.GetListAsync(startId, batchSize, endTime));
        }
    }
}
