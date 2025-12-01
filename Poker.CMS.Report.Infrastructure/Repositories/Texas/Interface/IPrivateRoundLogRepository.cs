using Poker.CMS.Report.Infrastructure.Entities.Texas;

namespace Poker.CMS.Report.Infrastructure.Repositories.Texas.Interface
{
    public interface IPrivateRoundLogRepository
    {
        IEnumerable<PrivateRoundLog> GetList(string latestTime, int batchSize);
        IEnumerable<PrivateRoundLog> GetListByRoundId(List<string> roundIds);
    }
}