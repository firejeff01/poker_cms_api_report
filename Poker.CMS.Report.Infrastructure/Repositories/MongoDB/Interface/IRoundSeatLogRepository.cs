using Poker.CMS.Report.Infrastructure.Entities.MongoDB;

namespace Poker.CMS.Report.Infrastructure.Repositories.MongoDB.Interface
{
    public interface IRoundSeatLogRepository
    {
        public Task<List<RoundSeatLog>> GetList(long clientUid, DateTime startTime, DateTime endTime);
    }
}
