using MongoDB.Driver;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.IndexDefinitions.Report.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;

namespace Poker.CMS.Report.Infrastructure.IndexDefinitions.Report
{
    public class DepositLogIndex : IMongoIndexDefinition
    {
        private readonly IMongoDbRepository _mongoDb;

        public DepositLogIndex(IMongoDbRepository mongoDb)
        {
            _mongoDb = mongoDb;
        }

        public async Task EnsureIndexesAsync()
        {
            var collection = _mongoDb.GetCollection<DepositLog>();

            // 定義要建立的索引們
            var indexesToCreate = new[]
            {
                new CreateIndexModel<DepositLog>(
                    Builders<DepositLog>.IndexKeys.Ascending(x => x.Pk),
                    new CreateIndexOptions { Name = "pk_1", Unique = true }),
                new CreateIndexModel<DepositLog>(
                    Builders<DepositLog>.IndexKeys.Descending(x => x.CreateTime),
                    new CreateIndexOptions { Name = "create_time_-1"}),
            };

            await MongoIndexHelper.EnsureIndexesAsync(collection, indexesToCreate);
        }
    }
}