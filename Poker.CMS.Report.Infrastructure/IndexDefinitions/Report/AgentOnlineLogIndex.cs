using MongoDB.Driver;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.IndexDefinitions.Report.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;

namespace Poker.CMS.Report.Infrastructure.IndexDefinitions.Report
{
    public class AgentOnlineLogIndex : IMongoIndexDefinition
    {
        private readonly IMongoDbRepository _mongoDb;

        public AgentOnlineLogIndex(IMongoDbRepository mongoDb)
        {
            _mongoDb = mongoDb;
        }

        public async Task EnsureIndexesAsync()
        {
            var collection = _mongoDb.GetCollection<AgentOnlineLog>();

            // 定義要建立的索引們
            var indexesToCreate = new[]
            {
                new CreateIndexModel<AgentOnlineLog>(
                    Builders<AgentOnlineLog>.IndexKeys
                    .Ascending(x => x.ServerId)
                    .Ascending(x => x.GaId)
                    .Ascending(x => x.AgentId)
                    .Descending(x => x.CreateTime),
                    new CreateIndexOptions { Name = "server_id_1_ga_id_1_agent_id_1_create_time_-1", Unique = true}),

                new CreateIndexModel<AgentOnlineLog>(
                    Builders<AgentOnlineLog>.IndexKeys.Descending(x => x.CreateTime),
                    new CreateIndexOptions { Name = "create_time_-1"}),

                new CreateIndexModel<AgentOnlineLog>(
                    Builders<AgentOnlineLog>.IndexKeys.Ascending(x => x.GaId),
                    new CreateIndexOptions { Name = "ga_id_1"}),

                new CreateIndexModel<AgentOnlineLog>(
                    Builders<AgentOnlineLog>.IndexKeys.Ascending(x => x.AgentId),
                    new CreateIndexOptions { Name = "agent_id_1"}),
            };

            await MongoIndexHelper.EnsureIndexesAsync(collection, indexesToCreate);
        }
    }
}
