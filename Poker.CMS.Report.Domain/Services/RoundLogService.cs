using MongoDB.Driver;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using RoundLog = Poker.CMS.Report.Infrastructure.Entities.MongoDB.RoundLog;

namespace Poker.CMS.Report.Domain.Services
{
    public class RoundLogService: IRoundLogService
    {
        private readonly IMongoDbRepository _mongoDb;

        public RoundLogService(IMongoDbRepository mongoDb)
        {
            _mongoDb = mongoDb;
        }

        public async Task<RoundLog> GetAsync(string roundId)
        {
            var collection = _mongoDb.GetCollection<RoundLog>();

            var filterBuilder = Builders<RoundLog>.Filter;
            var filter = filterBuilder.Eq(x => x.RoundId, roundId);

            return await collection.Find(filter).FirstOrDefaultAsync();
        }
    }
}