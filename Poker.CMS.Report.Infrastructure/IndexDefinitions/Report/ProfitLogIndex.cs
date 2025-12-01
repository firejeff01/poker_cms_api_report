using MongoDB.Driver;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.IndexDefinitions.Report.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;

namespace Poker.CMS.Report.Infrastructure.IndexDefinitions.Report
{
    public class ProfitLogIndex : IMongoIndexDefinition
    {
        private readonly IMongoDbRepository _mongoDb;

        public ProfitLogIndex(IMongoDbRepository mongoDb)
        {
            _mongoDb = mongoDb;
        }

        public async Task EnsureIndexesAsync()
        {
            var collection = _mongoDb.GetCollection<ProfitLog>();

            // 定義要建立的索引們
            var indexesToCreate = new[]
            {
                new CreateIndexModel<ProfitLog>(
                    Builders<ProfitLog>.IndexKeys.Ascending(x => x.Cause).Ascending(x => x.Pk),
                    new CreateIndexOptions { Name = "cause_1_pk_1", Unique = true}),

                new CreateIndexModel<ProfitLog>(
                    Builders<ProfitLog>.IndexKeys.Ascending(x => x.Cause),
                    new CreateIndexOptions { Name = "cause_1"}),

                new CreateIndexModel<ProfitLog>(
                    Builders<ProfitLog>.IndexKeys.Descending(x => x.DateTime),
                    new CreateIndexOptions { Name = "date_time_-1"}),
            };

            await MongoIndexHelper.EnsureIndexesAsync(collection, indexesToCreate);
        }
    }
}
