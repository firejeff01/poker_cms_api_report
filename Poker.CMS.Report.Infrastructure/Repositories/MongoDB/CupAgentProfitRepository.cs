using MongoDB.Driver;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Repositories.MongoDB
{
    public class CupAgentProfitRepository : ICupAgentProfitRepository
    {
        private readonly IMongoDbRepository _mongoDb;

        public CupAgentProfitRepository(IMongoDbRepository mongoDb)
        {
            _mongoDb = mongoDb;
        }

        public async Task<List<CupAgentProfit>> GetByTimeRangeAsync(DateTime startTime, DateTime endTime)
        {
            var collection = _mongoDb.GetCollection<CupAgentProfit>();

            var filter = Builders<CupAgentProfit>.Filter.And(
                Builders<CupAgentProfit>.Filter.Gte(x => x.StartTime, startTime.ToUniversalTime()),
                Builders<CupAgentProfit>.Filter.Lte(x => x.EndTime, endTime.ToUniversalTime())
            );

            var items = await collection.Find(filter).ToListAsync();
            return items;
        }
    }
}


