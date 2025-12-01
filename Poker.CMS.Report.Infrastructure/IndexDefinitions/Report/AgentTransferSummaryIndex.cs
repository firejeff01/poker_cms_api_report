using MongoDB.Driver;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.IndexDefinitions.Report.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;

namespace Poker.CMS.Report.Infrastructure.IndexDefinitions.Report
{
    public class AgentTransferSummaryIndex : IMongoIndexDefinition
    {
        private readonly IMongoDbRepository _mongoDb;

        public AgentTransferSummaryIndex(IMongoDbRepository mongoDb)
        {
            _mongoDb = mongoDb;
        }

        public async Task EnsureIndexesAsync()
        {
            var collection = _mongoDb.GetCollection<AgentTransferSummary>();

            // 定義要建立的索引們
            var indexesToCreate = new[]
            {
                new CreateIndexModel<AgentTransferSummary>(
                    Builders<AgentTransferSummary>.IndexKeys.Descending(x => x.StartDateTime).Descending(x => x.EndDateTime),
                    new CreateIndexOptions { Name = "start_datetime_-1_end_datetime_-1"}),

                new CreateIndexModel<AgentTransferSummary>(
                    Builders<AgentTransferSummary>.IndexKeys.Ascending(x => x.GaId),
                    new CreateIndexOptions { Name = "ga_id_1"}),

                new CreateIndexModel<AgentTransferSummary>(
                    Builders<AgentTransferSummary>.IndexKeys.Ascending(x => x.AgentId),
                    new CreateIndexOptions { Name = "agent_id_1"}),
            };

            await MongoIndexHelper.EnsureIndexesAsync(collection, indexesToCreate);
        }
    }
}