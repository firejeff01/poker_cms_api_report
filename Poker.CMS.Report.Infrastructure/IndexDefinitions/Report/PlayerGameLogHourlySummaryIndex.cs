using MongoDB.Driver;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.IndexDefinitions.Report.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;

namespace Poker.CMS.Report.Infrastructure.IndexDefinitions.Report
{
    public class PlayerGameLogHourlySummaryIndex : IMongoIndexDefinition
    {
        private readonly IMongoDbRepository _mongoDb;

        public PlayerGameLogHourlySummaryIndex(IMongoDbRepository mongoDb)
        {
            _mongoDb = mongoDb;
        }

        public async Task EnsureIndexesAsync()
        {
            var collection = _mongoDb.GetCollection<PlayerGameLogHourlySummary>();

            // 定義要建立的索引們
            var indexesToCreate = new[]
            {
                new CreateIndexModel<PlayerGameLogHourlySummary>(
                    Builders<PlayerGameLogHourlySummary>.IndexKeys.Descending(x => x.ClientUid).Descending(x => x.Year).Descending(x => x.Month).Descending(x => x.Day).Descending(x => x.Hour),
                    new CreateIndexOptions { Name = "client_uid_1_year_1_month_1_day_1_hour_1"}),

                new CreateIndexModel<PlayerGameLogHourlySummary>(
                    Builders<PlayerGameLogHourlySummary>.IndexKeys.Descending(x => x.SummaryTime),
                    new CreateIndexOptions { Name = "summary_time_1"}),

                 new CreateIndexModel<PlayerGameLogHourlySummary>(
                    Builders<PlayerGameLogHourlySummary>.IndexKeys.Descending(x => x.SummaryTime).Ascending(x => x.ClientUid),
                    new CreateIndexOptions { Name = "summary_time_-1_client_uid_1", Unique = true}),
            };

            await MongoIndexHelper.EnsureIndexesAsync(collection, indexesToCreate);
        }
    }
}
