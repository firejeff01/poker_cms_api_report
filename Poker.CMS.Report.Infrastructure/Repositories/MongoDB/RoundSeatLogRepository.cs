using MongoDB.Driver;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.MongoDB.Interface;

namespace Poker.CMS.Report.Infrastructure.Repositories.MongoDB
{
    public class RoundSeatLogRepository : IRoundSeatLogRepository
    {
        private readonly IMongoDbRepository _mongoDb;

        public RoundSeatLogRepository(IMongoDbRepository mongoDb)
        {
            _mongoDb = mongoDb;
        }

        public async Task<List<RoundSeatLog>> GetList(long clientUid, DateTime startTime, DateTime endTime)
        {
            var collection = _mongoDb.GetCollection<RoundSeatLog>();

            var filter = Builders<RoundSeatLog>.Filter.And(
                Builders<RoundSeatLog>.Filter.Eq(x => x.ClientUid, clientUid),
                Builders<RoundSeatLog>.Filter.Gte(x => x.RoundEndTime, startTime.ToUniversalTime()),
                Builders<RoundSeatLog>.Filter.Lte(x => x.RoundEndTime, endTime.ToUniversalTime()),
                Builders<RoundSeatLog>.Filter.Or(
                    Builders<RoundSeatLog>.Filter.Lt(x => x.ServerId, 11),
                    Builders<RoundSeatLog>.Filter.Gt(x => x.ServerId, 20)
                )
            );
            var result = await collection.Find(filter).ToListAsync();
            return result;
        }
    }
}