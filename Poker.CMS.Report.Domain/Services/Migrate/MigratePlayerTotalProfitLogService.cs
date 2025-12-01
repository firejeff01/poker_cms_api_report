using AutoMapper;
using MongoDB.Bson;
using MongoDB.Driver;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.TexasSys.Interface;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    public class MigratePlayerTotalProfitLogService : IMigratePlayerTotalProfitLogService
    {
        private readonly IMongoDbRepository _mongoDb;
        private readonly IAccountRepository _accountRepo;
        private readonly IMapper _mapper;
        private const int _batchSize = 10000;

        public MigratePlayerTotalProfitLogService(
            IMongoDbRepository mongoDb,
            IAccountRepository accountRepo,
            IMapper mapper)
        {
            _mongoDb = mongoDb;
            _accountRepo = accountRepo;
            _mapper = mapper;
        }

        public async Task MigrateAsync()
        {
            var collection = _mongoDb.GetCollection<PlayerTotalProfitLog>();

            DateTime lastUpdateTime = await GetLastUpdateTimeAsync();

            var list = await GetDataAsync(lastUpdateTime);

            if (!list.Any())
                return;

            int batchSize = 10000;
            foreach (var batchList in list.Chunk(batchSize))
            {
                var writes = new List<WriteModel<PlayerTotalProfitLog>>();

                foreach (var item in batchList)
                {
                    var filter = Builders<PlayerTotalProfitLog>.Filter.Eq(x => x.ClientUid, item.ClientUid);
                    var update = Builders<PlayerTotalProfitLog>.Update
                        .SetOnInsert(x => x.Pk, item.Pk)
                        .SetOnInsert(x => x.StartDateTime, item.StartDateTime)
                        .Set(x => x.Nickname, item.Nickname)
                        .Set(x => x.Account, item.Account)
                        .Inc(x => x.GoldAdd, item.GoldAdd)
                        .Set(x => x.LastCalculatedDateTime, item.LastCalculatedDateTime)
                        .Set(x => x.UpdateDateTime, DateTime.UtcNow);

                    writes.Add(new UpdateOneModel<PlayerTotalProfitLog>(filter, update) { IsUpsert = true });
                }

                if (writes.Count > 0)
                {
                    await collection.BulkWriteAsync(writes, new BulkWriteOptions { IsOrdered = false });
                }
            }
        }

        private async Task<DateTime> GetLastUpdateTimeAsync()
        {
            var collection = _mongoDb.GetCollection<PlayerTotalProfitLog>();

            var result = await collection
                .Find(FilterDefinition<PlayerTotalProfitLog>.Empty)
                .SortByDescending(x => x.LastCalculatedDateTime)
                .Limit(1)
                .FirstOrDefaultAsync();

            return result?.LastCalculatedDateTime ?? DateTime.UtcNow;
        }

        private async Task<IEnumerable<PlayerTotalProfitLog>> GetDataAsync(DateTime lastUpdateTime)
        {
            var groupedData = await GetGroupedGameLogsAsync(lastUpdateTime);

            return MapToPlayerTotalProfitLogs(groupedData);
        }

        private async Task<List<BsonDocument>> GetGroupedGameLogsAsync(DateTime lastUpdateTime)
        {
            var collection = _mongoDb.GetCollection<PlayerGameLog>();

            var pipeline = new[]
            {
                new BsonDocument("$match", new BsonDocument("update_datetime", new BsonDocument("$lte", lastUpdateTime))),
                new BsonDocument("$group", new BsonDocument
                {
                    { "_id", "$client_uid" },
                    { "GoldAdd", new BsonDocument("$sum", "$gold_add") },
                    { "Pk", new BsonDocument("$first", "$uid") },
                    { "Nickname", new BsonDocument("$first", "$nickname") },
                    { "Account", new BsonDocument("$first", "$account") },
                    { "UpdateDateTime", new BsonDocument("$max", "$update_datetime") }
                })
            };

            return await collection.Aggregate<BsonDocument>(pipeline).ToListAsync();
        }

        private IEnumerable<PlayerTotalProfitLog> MapToPlayerTotalProfitLogs(IEnumerable<BsonDocument> groupedData)
        {
            var accounts = _accountRepo.GetList();

            foreach (var doc in groupedData)
            {
                var clientUid = doc["_id"].AsInt64;
                var accountInfo = accounts.FirstOrDefault(a => a.ClientUid == clientUid);

                yield return new PlayerTotalProfitLog
                {
                    Pk = doc["Pk"].AsInt64,
                    ClientUid = clientUid,
                    Nickname = doc["Nickname"].AsString,
                    Account = doc["Account"].AsString,
                    GoldAdd = doc["GoldAdd"].AsInt64,
                    StartDateTime = accountInfo?.CreateTime ?? DateTime.MinValue,
                    LastCalculatedDateTime = doc["UpdateDateTime"].ToUniversalTime(),
                    UpdateDateTime = DateTime.UtcNow
                };
            }
        }
    }
}
