using MongoDB.Driver;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.IndexDefinitions.Report.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;

namespace Poker.CMS.Report.Infrastructure.IndexDefinitions.Report
{
    public class TableProfitLogIndex : IMongoIndexDefinition
    {
        private readonly IMongoDbRepository _mongoDb;

        public TableProfitLogIndex(IMongoDbRepository mongoDb)
        {
            _mongoDb = mongoDb;
        }

        public async Task EnsureIndexesAsync()
        {
            var collection = _mongoDb.GetCollection<TableProfitLog>();

            // 定義要建立的索引們
            var indexesToCreate = new[]
            {
                new CreateIndexModel<TableProfitLog>(
                    Builders<TableProfitLog>.IndexKeys.Descending(x => x.StartDateTime),
                    new CreateIndexOptions { Name = "start_datetime_-1" }),

                new CreateIndexModel<TableProfitLog>(
                    Builders<TableProfitLog>.IndexKeys.Ascending(x => x.GaId),
                    new CreateIndexOptions { Name = "ga_id_1" }),

                new CreateIndexModel<TableProfitLog>(
                    Builders<TableProfitLog>.IndexKeys.Ascending(x => x.AgentId),
                    new CreateIndexOptions { Name = "agent_id_1" }),

                new CreateIndexModel<TableProfitLog>(
                    Builders<TableProfitLog>.IndexKeys.Ascending(x => x.IsPublic),
                    new CreateIndexOptions { Name = "is_public_1" }),

                new CreateIndexModel<TableProfitLog>(
                    Builders<TableProfitLog>.IndexKeys.Ascending(x => x.SeaType),
                    new CreateIndexOptions { Name = "sea_type_1" }),

                new CreateIndexModel<TableProfitLog>(
                    Builders<TableProfitLog>.IndexKeys.Ascending(x => x.GameNickname),
                    new CreateIndexOptions { Name = "game_nickname_1" }),

                new CreateIndexModel<TableProfitLog>(
                    Builders<TableProfitLog>.IndexKeys.Ascending(x => x.RuleLv),
                    new CreateIndexOptions { Name = "rule_lv_1" }),

                new CreateIndexModel<TableProfitLog>(
                    Builders<TableProfitLog>.IndexKeys
                    .Ascending(x => x.TableId)
                    .Ascending(x => x.ServerId)
                    .Ascending(x => x.GaId)
                    .Ascending(x => x.AgentId)
                    .Ascending(x => x.IsPublic)
                    .Ascending(x => x.SeaType)
                    .Ascending(x => x.GameNickname)
                    .Ascending(x => x.RuleLv)
                    .Descending(x => x.CreateTime)
                    .Descending(x => x.StartDateTime)
                    .Descending(x => x.EndDateTime),
                    new CreateIndexOptions { Name = "table_id_1_server_id_1_ga_id_1_agent_id_1_is_public_1_sea_type_1_game_nickname_1_rule_lv_1_create_time_-1_start_datetime_-1_end_datetime_-1", Unique = true }),
            };

            await MongoIndexHelper.EnsureIndexesAsync(collection, indexesToCreate);
        }
    }
}
