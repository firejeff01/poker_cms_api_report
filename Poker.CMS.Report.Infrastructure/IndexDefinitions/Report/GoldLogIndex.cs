using MongoDB.Driver;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.IndexDefinitions.Report.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;

namespace Poker.CMS.Report.Infrastructure.IndexDefinitions.Report
{
    public class GoldLogIndex : IMongoIndexDefinition
    {
        private readonly IMongoDbRepository _mongoDb;

        public GoldLogIndex(IMongoDbRepository mongoDb)
        {
            _mongoDb = mongoDb;
        }

        public async Task EnsureIndexesAsync()
        {
            var collection = _mongoDb.GetCollection<GoldLog>();

            // 定義要建立的索引們
            var indexesToCreate = new[]
            {
                new CreateIndexModel<GoldLog>(
                    Builders<GoldLog>.IndexKeys.Ascending(x => x.Pk),
                    new CreateIndexOptions { Name = "pk_1", Unique = true }),
                new CreateIndexModel<GoldLog>(
                    Builders<GoldLog>.IndexKeys.Descending(x => x.CreateTime),
                    new CreateIndexOptions { Name = "create_time_-1"}),
                new CreateIndexModel<GoldLog>(
                    Builders<GoldLog>.IndexKeys.Ascending(x => x.ClientUid),
                    new CreateIndexOptions { Name = "client_uid_1"}),

                new CreateIndexModel<GoldLog>(
                    Builders<GoldLog>.IndexKeys.Ascending(x => x.GaId),
                    new CreateIndexOptions { Name = "ga_id_1"}),

                new CreateIndexModel<GoldLog>(
                    Builders<GoldLog>.IndexKeys.Ascending(x => x.AgentId),
                    new CreateIndexOptions { Name = "agent_id_1"}),

                new CreateIndexModel<GoldLog>(
                    Builders<GoldLog>.IndexKeys.Descending(x => x.CreateTime)
                    .Ascending(x => x.Cause)
                    .Ascending(x => x.GoldType)
                    .Ascending(x => x.ClientUid),
                    new CreateIndexOptions { Name = "create_time_-1_cause_1_gold_type_1_client_uid_1"}),

                new CreateIndexModel<GoldLog>(
                    Builders<GoldLog>.IndexKeys.Descending(x => x.CreateTime)
                    .Ascending(x => x.Cause)
                    .Ascending(x => x.GoldType)
                    .Ascending(x => x.PlayerNickname),
                    new CreateIndexOptions { Name = "create_time_-1_cause_1_gold_type_1_player_nickname_1"}),
            };

            await MongoIndexHelper.EnsureIndexesAsync(collection, indexesToCreate);
        }
    }
}