using MongoDB.Driver;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.IndexDefinitions.Report.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;

namespace Poker.CMS.Report.Infrastructure.IndexDefinitions.Report
{
    public class AgentProfitOldIndex : IMongoIndexDefinition
    {
        private readonly IMongoDbRepository _mongoDb;

        public AgentProfitOldIndex(IMongoDbRepository mongoDb)
        {
            _mongoDb = mongoDb;
        }

        public async Task EnsureIndexesAsync()
        {
            var collection = _mongoDb.GetCollection<AgentProfitOld>();

            // 定義要建立的索引們
            var indexesToCreate = new[]
            {
                new CreateIndexModel<AgentProfitOld>(
                    Builders<AgentProfitOld>.IndexKeys.Ascending(x => x.Source).Ascending(x => x.Pk),
                    new CreateIndexOptions { Name = "source_1_pk_1", Unique = true}),

                new CreateIndexModel<AgentProfitOld>(
                    Builders<AgentProfitOld>.IndexKeys.Descending(x => x.CreateTime),
                    new CreateIndexOptions { Name = "create_time_-1"}),

                new CreateIndexModel<AgentProfitOld>(
                    Builders<AgentProfitOld>.IndexKeys.Ascending(x => x.GaId),
                    new CreateIndexOptions { Name = "ga_id_1"}),

                new CreateIndexModel<AgentProfitOld>(
                    Builders<AgentProfitOld>.IndexKeys.Ascending(x => x.AgentId),
                    new CreateIndexOptions { Name = "agent_id_1"}),          
        };

        await MongoIndexHelper.EnsureIndexesAsync(collection, indexesToCreate);
    }
}
}