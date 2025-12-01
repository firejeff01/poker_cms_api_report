using AutoMapper;
using MongoDB.Bson;
using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Entity = Poker.CMS.Report.Infrastructure.Entities;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    public class MigrateAgentTransferService : IMigrateDataProviderEndTime<AgentTransfer>
    {
        private readonly IMongoDbRepository _mongoDb;
        private readonly IMapper _mapper;

        public MigrateAgentTransferService(
            IMongoDbRepository mongoDb,
            IMapper mapper)
        {
            _mongoDb = mongoDb;
            _mapper = mapper;
        }

        private FilterDefinition<GoldLog> GetFilterForMigrateFromGoldLogToAgentTransfer(long startId, DateTime endTime)
        {
            var filterBuilder = Builders<GoldLog>.Filter;

            var causes = new List<GoldCause> { GoldCause.Deposit, GoldCause.Withdrawal };

            var filters = filterBuilder.Gte(x => x.Pk, startId)
                        & filterBuilder.Lte(x => x.CreateTime, endTime)
                        & filterBuilder.In(x => x.Cause, causes);

            return filters;
        }

        public async Task<IEnumerable<AgentTransfer>> GetBatchListAsync(long startId, int batchSize, DateTime endTime)
        {
            var collection = _mongoDb.GetCollection<GoldLog>();

            var filters = GetFilterForMigrateFromGoldLogToAgentTransfer(startId, endTime);

            var list = await collection.Find(filters).Limit(batchSize).ToListAsync();

            var result = _mapper.Map<IEnumerable<AgentTransfer>>(list);

            return result;
        }

        public async Task<int> GetTotalCountAsync(long startId, DateTime endTime)
        {
            var collection = _mongoDb.GetCollection<GoldLog>();

            var filters = GetFilterForMigrateFromGoldLogToAgentTransfer(startId, endTime);

            var count = await collection.Find(filters).CountDocumentsAsync();

            return (int)count;
        }

        public async Task<long> GetStartIdAsync()
        {
            var collection = _mongoDb.GetCollection<AgentTransfer>();

            var pipeline = new[]
            {
                new BsonDocument("$sort", new BsonDocument("pk", -1)),
                new BsonDocument("$limit", 1)
            };

            var result = collection.Aggregate<BsonDocument>(pipeline);

            var document = await result.FirstOrDefaultAsync();

            if (document == null)
                return 0;

            long startId = (long)(document["pk"] ?? 0);

            startId++;
            return startId;
        }
    }
}