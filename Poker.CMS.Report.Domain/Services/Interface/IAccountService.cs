using Account = Poker.CMS.Report.Domain.Models.Account;

namespace Poker.CMS.Report.Domain.Services.Interface
{
    public interface IAccountService
    {
        List<Account> GetListByUid(List<long> uids);
        int GetAccountAmount(int? gaId, int? agentId);
        void SetAccountInfo<T>(ref List<T> data);
    }
}
