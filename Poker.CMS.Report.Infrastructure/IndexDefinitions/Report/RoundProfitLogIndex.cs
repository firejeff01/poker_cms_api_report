using MongoDB.Driver;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.IndexDefinitions.Report.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;

namespace Poker.CMS.Report.Infrastructure.IndexDefinitions.Report
{
    public class RoundProfitLogIndex : IMongoIndexDefinition
    {
        private readonly IMongoDbRepository _mongoDb;

        public RoundProfitLogIndex(IMongoDbRepository mongoDb)
        {
            _mongoDb = mongoDb;
        }

        public async Task EnsureIndexesAsync()
        {
            var collection = _mongoDb.GetCollection<RoundProfitLog>();

            // 定義要建立的索引們
            var indexesToCreate = new[]
            {
                new CreateIndexModel<RoundProfitLog>(
                    Builders<RoundProfitLog>.IndexKeys.Ascending(x => x.Pk),
                    new CreateIndexOptions { Name = "pk_1", Unique = true }),

                new CreateIndexModel<RoundProfitLog>(
                    Builders<RoundProfitLog>.IndexKeys.Ascending(x => x.RoundEndTime),
                    new CreateIndexOptions { Name = "round_end_time_1"}),

                new CreateIndexModel<RoundProfitLog>(
                    Builders<RoundProfitLog>.IndexKeys
                    .Descending(x => x.TableId)
                    .Descending(x => x.ServerId)
                    .Descending(x => x.GaId)
                    .Descending(x => x.AgentId)
                    .Descending(x => x.RuleId)
                    .Descending(x => x.IsPublic)
                    .Descending(x => x.SeaType)
                    .Ascending(x => x.TableCreateTime),
                    new CreateIndexOptions
                    {
                        Name = "table_id_1_server_id_1_ga_id_1_agent_id_1_rule_id_1_is_public_1_sea_type_1_table_create_time_-1"
                    }),
            };

            await MongoIndexHelper.EnsureIndexesAsync(collection, indexesToCreate);
        }
    }
}
