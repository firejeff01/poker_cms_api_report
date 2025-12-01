using MongoDB.Driver;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.IndexDefinitions.Report.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;

namespace Poker.CMS.Report.Infrastructure.IndexDefinitions.Report
{
    public class RoundSeatLogIndex : IMongoIndexDefinition
    {
        private readonly IMongoDbRepository _mongoDb;

        public RoundSeatLogIndex(IMongoDbRepository mongoDb)
        {
            _mongoDb = mongoDb;
        }

        public async Task EnsureIndexesAsync()
        {
            var collection = _mongoDb.GetCollection<RoundSeatLog>();

            // 定義要建立的索引們
            var indexesToCreate = new[]
            {
                new CreateIndexModel<RoundSeatLog>(
                    Builders<RoundSeatLog>.IndexKeys.Ascending(x => x.Pk),
                    new CreateIndexOptions { Name = "pk_1", Unique = true }),

                new CreateIndexModel<RoundSeatLog>(
                    Builders<RoundSeatLog>.IndexKeys.Descending(x => x.RoundEndTime),
                    new CreateIndexOptions { Name = "round_end_time_-1" }),

                new CreateIndexModel<RoundSeatLog>(
                    Builders<RoundSeatLog>.IndexKeys.Ascending(x => x.GaId),
                    new CreateIndexOptions { Name = "ga_id_1" }),

                new CreateIndexModel<RoundSeatLog>(
                    Builders<RoundSeatLog>.IndexKeys.Ascending(x => x.AgentId),
                    new CreateIndexOptions { Name = "agent_id_1" }),

                new CreateIndexModel<RoundSeatLog>(
                    Builders<RoundSeatLog>.IndexKeys.Ascending(x => x.ClientUid),
                    new CreateIndexOptions { Name = "client_uid_1" }),

                new CreateIndexModel<RoundSeatLog>(
                    Builders<RoundSeatLog>.IndexKeys.Ascending(x => x.RoundId),
                    new CreateIndexOptions { Name = "round_id_1" }),

                new CreateIndexModel<RoundSeatLog>(
                    Builders<RoundSeatLog>.IndexKeys.Ascending(x => x.BetId),
                    new CreateIndexOptions { Name = "bet_id_1" }),

                 new CreateIndexModel<RoundSeatLog>(
                    Builders<RoundSeatLog>.IndexKeys.Ascending(x => x.ServerId),
                    new CreateIndexOptions { Name = "server_id_1" }),
                };

            await MongoIndexHelper.EnsureIndexesAsync(collection, indexesToCreate);
        }
    }
}