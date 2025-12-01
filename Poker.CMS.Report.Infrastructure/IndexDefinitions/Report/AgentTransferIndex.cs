using MongoDB.Driver;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.IndexDefinitions.Report.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;

namespace Poker.CMS.Report.Infrastructure.IndexDefinitions.Report
{
    public class AgentTransferIndex : IMongoIndexDefinition
    {
        private readonly IMongoDbRepository _mongoDb;

        public AgentTransferIndex(IMongoDbRepository mongoDb)
        {
            _mongoDb = mongoDb;
        }

        public async Task EnsureIndexesAsync()
        {
            var collection = _mongoDb.GetCollection<AgentTransfer>();

            // 定義要建立的索引們
            var indexesToCreate = new[]
            {
                new CreateIndexModel<AgentTransfer>(
                    Builders<AgentTransfer>.IndexKeys.Ascending(x => x.Pk),
                    new CreateIndexOptions { Name = "pk_1", Unique = true}),

                new CreateIndexModel<AgentTransfer>(
                    Builders<AgentTransfer>.IndexKeys.Descending(x => x.CreateTime),
                    new CreateIndexOptions { Name = "create_time_-1"}),

                new CreateIndexModel<AgentTransfer>(
                    Builders<AgentTransfer>.IndexKeys.Ascending(x => x.AgentName),
                    new CreateIndexOptions { Name = "agent_name_1"}),

                new CreateIndexModel<AgentTransfer>(
                    Builders<AgentTransfer>.IndexKeys.Ascending(x => x.CompanyName),
                    new CreateIndexOptions { Name = "company_name_1"}),

                new CreateIndexModel<AgentTransfer>(
                    Builders<AgentTransfer>.IndexKeys.Ascending(x => x.Account),
                    new CreateIndexOptions { Name = "account_1"}),

                new CreateIndexModel<AgentTransfer>(
                    Builders<AgentTransfer>.IndexKeys.Ascending(x => x.ClientUid),
                    new CreateIndexOptions { Name = "client_uid_1"}),

            };

            await MongoIndexHelper.EnsureIndexesAsync(collection, indexesToCreate);
        }
    }
}