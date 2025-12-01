using MongoDB.Driver;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.IndexDefinitions.Report.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
namespace Poker.CMS.Report.Infrastructure.IndexDefinitions.Report
{
    public class RoundLogIndex : IMongoIndexDefinition
    {
        private readonly IMongoDbRepository _mongoDb;

        public RoundLogIndex(IMongoDbRepository mongoDb)
        {
            _mongoDb = mongoDb;
        }

        public async Task EnsureIndexesAsync()
        {
            var collection = _mongoDb.GetCollection<RoundLog>();

            // 定義要建立的索引們
            var indexesToCreate = new[]
            {
                new CreateIndexModel<RoundLog>(
                    Builders<RoundLog>.IndexKeys.Ascending(x => x.Pk),
                    new CreateIndexOptions { Name = "pk_1"}),

                new CreateIndexModel<RoundLog>(
                    Builders<RoundLog>.IndexKeys.Ascending(x => x.RoundId),
                    new CreateIndexOptions { Name = "round_id_1"}),
            };

            await MongoIndexHelper.EnsureIndexesAsync(collection, indexesToCreate);
        }
    }
}