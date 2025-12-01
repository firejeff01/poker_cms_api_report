using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Shared.Settings;
using Entity = Poker.CMS.Report.Infrastructure.Entities;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    public class MigrateProfitLogFromShopEarningsService : IMigrateDataProviderEndTime<ProfitLog>
    {
        private readonly IMongoDbRepository _mongoDb;
        private readonly IMapper _mapper;

        public MigrateProfitLogFromShopEarningsService(
            IMongoDbRepository mongoDb,
            IMapper mapper)
        {
            _mongoDb = mongoDb;
            _mapper = mapper;
        }

        public async Task<long> GetStartIdAsync()
        {
            var collection = _mongoDb.GetCollection<ProfitLog>();

            var pipeline = new[]
            {
                new BsonDocument("$match", new BsonDocument("cause", (int)GoldCause.ShopConsume)),
                new BsonDocument("$sort", new BsonDocument("pk", -1)),
                new BsonDocument("$limit", 1)
            };

            var result = collection.Aggregate<BsonDocument>(pipeline);

            var document = await result.FirstOrDefaultAsync();

            if (document == null)
                return 0;

            long startId = (long)(document["pk"] ?? 0);

            startId++;
            return startId;
        }

        public async Task<int> GetTotalCountAsync(long startId, DateTime endTime)
        {
            var collection = _mongoDb.GetCollection<StoreTradeLog>();

            var filters = GetFilterForProfitLog(startId, endTime);

            var count = await collection.Find(filters).CountDocumentsAsync();

            return (int)count;
        }

        public async Task<IEnumerable<ProfitLog>> GetBatchListAsync(long startId, int batchSize, DateTime endTime)
        {
            var collection = _mongoDb.GetCollection<StoreTradeLog>();

            var filters = GetFilterForProfitLog(startId, endTime);

            var list = await collection.Find(filters).Limit(batchSize).ToListAsync();

            var result = list.Select(shopEarnings => new ProfitLog
            {
                Pk = shopEarnings.Pk,
                Uid = shopEarnings.Uid,
                GaId = shopEarnings.GaId,
                AgentId = shopEarnings.AgentId,
                AgentName = shopEarnings.AgentName,
                OrderId = shopEarnings.OrderId,
                Account = shopEarnings.Account,
                Cause = (int)GoldCause.ShopConsume,
                ShopRevenue = shopEarnings.GaSplitGold + shopEarnings.AgentSplitGold,
                ShopSplit = shopEarnings.AgentSplit,
                DateTime = shopEarnings.CreateTime
            }).ToList();

            return result;
        }

        private FilterDefinition<StoreTradeLog> GetFilterForProfitLog(long startId, DateTime endTime)
        {
            var filterBuilder = Builders<StoreTradeLog>.Filter;

            var filters = filterBuilder.Gte(x => x.Pk, startId)
                        & filterBuilder.Lte(x => x.CreateTime, endTime);

            return filters;
        }
    }
}