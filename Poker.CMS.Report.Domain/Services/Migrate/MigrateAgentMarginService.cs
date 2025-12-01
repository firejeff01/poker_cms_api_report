using AutoMapper;
using MongoDB.Driver;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Api.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.GameFunction.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    public class MigrateAgentMarginService : IMigrateAgentMarginService
    {
        private readonly IAgentDataRepository _agentDataRepo;
        private readonly IMapper _mapper;
        private readonly IMongoDbRepository _mongoDb;

        private readonly IAgentApiRepository _agentRepo;

        public MigrateAgentMarginService(
            IMapper mapper,
            IAgentDataRepository agentDataRepo,
            IMongoDbRepository mongoDb,
            IAgentApiRepository agentRepo
        )
        {
            _agentDataRepo = agentDataRepo;
            _mapper = mapper;
            _mongoDb = mongoDb;
            _agentRepo = agentRepo;
        }

        public async Task MigrateListAsync()
        {
            var collection = _mongoDb.GetCollection<AgentMargin>();
            collection.DeleteMany(Builders<AgentMargin>.Filter.Empty);

            var data = await GetBatchListAsync();

            var options = new InsertManyOptions { IsOrdered = false };

            await collection.InsertManyAsync(data, options);
        }

        /// <summary>
        /// Get the list to migrate to MongoDb
        /// </summary>
        /// <param name="startId"></param>
        /// <param name="batchSize"></param>
        /// <returns></returns>
        private async Task<IEnumerable<AgentMargin>> GetBatchListAsync()
        {
            var data = await _agentRepo.GetListAsync();
            var result = _mapper.Map<IEnumerable<AgentMargin>>(data);
            await SetMigrateExtraInfo(result);

            return result;
        }

        private async Task SetMigrateExtraInfo(IEnumerable<AgentMargin> data)
        {
            var agentDataList = _agentDataRepo.GetList();

            foreach (var row in data)
            {
                var agentData = agentDataList.FirstOrDefault(x => x.Pk == row.Pk);
                row.Margin = agentData?.Margin ?? 0;
            }
        }
    }
}