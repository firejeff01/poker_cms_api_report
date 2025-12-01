using Poker.CMS.Report.Infrastructure.Entities.TexasSys;

namespace Poker.CMS.Report.Infrastructure.Repositories.TexasSys.Interface
{
    public interface IAccountRepository
    {
        IEnumerable<Account> GetList();

        Task<IEnumerable<Account>> GetListAsync();

        IEnumerable<Account> GetAlivePlayers();

        IEnumerable<Account> GetListByUid(List<long> uids);

        IEnumerable<Account> GetListByClientUid(List<long> uids);
    }
}