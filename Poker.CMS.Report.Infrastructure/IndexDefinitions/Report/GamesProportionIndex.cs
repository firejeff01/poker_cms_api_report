using MongoDB.Driver;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.IndexDefinitions.Report.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;

namespace Poker.CMS.Report.Infrastructure.IndexDefinitions.Report
{
    public class GamesProportionIndex : IMongoIndexDefinition
    {
        private readonly IMongoDbRepository _mongoDb;

        public GamesProportionIndex(IMongoDbRepository mongoDb)
        {
            _mongoDb = mongoDb;
        }

        public async Task EnsureIndexesAsync()
        {
            var collection = _mongoDb.GetCollection<GamesProportion>();

            // 定義要建立的索引們
            var indexesToCreate = new[]
            {
                new CreateIndexModel<GamesProportion>(
                    Builders<GamesProportion>.IndexKeys.Descending(x => x.StartDateTime),
                    new CreateIndexOptions { Name = "start_datetime_-1"}),

                new CreateIndexModel<GamesProportion>(
                    Builders<GamesProportion>.IndexKeys.Ascending(x => x.GaId),
                    new CreateIndexOptions { Name = "ga_id_1"}),

                new CreateIndexModel<GamesProportion>(
                    Builders<GamesProportion>.IndexKeys.Ascending(x => x.AgentId),
                    new CreateIndexOptions { Name = "agent_id_1"}),
            };

            await MongoIndexHelper.EnsureIndexesAsync(collection, indexesToCreate);
        }
    }
}
