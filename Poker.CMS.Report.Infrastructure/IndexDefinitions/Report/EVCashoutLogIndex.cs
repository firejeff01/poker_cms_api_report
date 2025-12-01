using MongoDB.Driver;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.IndexDefinitions.Report.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;

namespace Poker.CMS.Report.Infrastructure.IndexDefinitions.Report
{
    public class EVCashoutLogIndex : IMongoIndexDefinition
    {
        private readonly IMongoDbRepository _mongoDb;

        public EVCashoutLogIndex(IMongoDbRepository mongoDb)
        {
            _mongoDb = mongoDb;
        }

        public async Task EnsureIndexesAsync()
        {
            var collection = _mongoDb.GetCollection<EVCashoutLog>();

            // 定義要建立的索引們
            var indexesToCreate = new[]
            {
                new CreateIndexModel<EVCashoutLog>(
                    Builders<EVCashoutLog>.IndexKeys.Ascending(x => x.Pk),
                    new CreateIndexOptions { Name = "pk_1", Unique = true }),

                new CreateIndexModel<EVCashoutLog>(
                    Builders<EVCashoutLog>.IndexKeys.Descending(x => x.RoundEndTime),
                    new CreateIndexOptions { Name = "round_end_time_-1" }),

                new CreateIndexModel<EVCashoutLog>(
                    Builders<EVCashoutLog>.IndexKeys.Ascending(x => x.EvTime),
                    new CreateIndexOptions { Name = "ev_time_-1" }),

                new CreateIndexModel<EVCashoutLog>(
                    Builders<EVCashoutLog>.IndexKeys.Ascending(x => x.GaId),
                    new CreateIndexOptions { Name = "ga_id_1" }),

                new CreateIndexModel<EVCashoutLog>(
                    Builders<EVCashoutLog>.IndexKeys.Ascending(x => x.AgentId),
                    new CreateIndexOptions { Name = "agent_id_1" }),
            };

            await MongoIndexHelper.EnsureIndexesAsync(collection, indexesToCreate);
        }
    }
}
