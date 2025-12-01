using MongoDB.Driver;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.IndexDefinitions.Report.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;

namespace Poker.CMS.Report.Infrastructure.IndexDefinitions.Report
{
    public class DashboardLogIndex : IMongoIndexDefinition
    {
        private readonly IMongoDbRepository _mongoDb;

        public DashboardLogIndex(IMongoDbRepository mongoDb)
        {
            _mongoDb = mongoDb;
        }

        public async Task EnsureIndexesAsync()
        {
            var collection = _mongoDb.GetCollection<DashboardLog>();

            // 定義要建立的索引們
            var indexesToCreate = new[]
            {
                new CreateIndexModel<DashboardLog>(
                    Builders<DashboardLog>.IndexKeys.Descending(x => x.StartDateTime),
                    new CreateIndexOptions { Name = "start_datetime_-1"}),

                new CreateIndexModel<DashboardLog>(
                    Builders<DashboardLog>.IndexKeys.Ascending(x => x.GaId),
                    new CreateIndexOptions { Name = "ga_id_1"}),

                new CreateIndexModel<DashboardLog>(
                    Builders<DashboardLog>.IndexKeys.Ascending(x => x.AgentId),
                    new CreateIndexOptions { Name = "agent_id_1"}),
            };

            await MongoIndexHelper.EnsureIndexesAsync(collection, indexesToCreate);
        }
    }
}
