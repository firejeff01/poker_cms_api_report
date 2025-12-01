using MongoDB.Driver;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Repositories.MongoDB
{
    public class CupPlayerProfitRepository : ICupPlayerProfitRepository
    {
        private readonly IMongoDbRepository _mongoDb;

        public CupPlayerProfitRepository(IMongoDbRepository mongoDb)
        {
            _mongoDb = mongoDb;
        }

        public async Task<List<CupPlayerProfit>> GetByTimeRangeAsync(DateTime startTime, DateTime endTime)
        {
            var collection = _mongoDb.GetCollection<CupPlayerProfit>();

            var filter = Builders<CupPlayerProfit>.Filter.And(
                Builders<CupPlayerProfit>.Filter.Gte(x => x.StartTime, startTime.ToUniversalTime()),
                Builders<CupPlayerProfit>.Filter.Lte(x => x.EndTime, endTime.ToUniversalTime())
            );

            var items = await collection.Find(filter).ToListAsync();
            return items;
        }
    }
}


