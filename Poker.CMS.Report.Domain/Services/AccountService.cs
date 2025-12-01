using AutoMapper;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.TexasSys.Interface;
using Account = Poker.CMS.Report.Infrastructure.Entities.TexasSys.Account;
using DbModel = Poker.CMS.Report.Infrastructure.Entities;
using Models_Account = Poker.CMS.Report.Domain.Models.Account;

namespace Poker.CMS.Report.Domain.Services
{
    public class AccountService(IAccountRepository accountRepo, IMapper mapper) : IAccountService
    {
        public List<Models_Account> GetListByUid(List<long> uids)
        {
            var accounts = accountRepo.GetListByUid(uids);
            return mapper.Map<List<Models_Account>>(accounts);
        }

        /// <summary>
        /// Set the account info for data
        /// </summary>
        /// <param name="data"></param>
        public int GetAccountAmount(int? gaId, int? agentId)
        {
            var accounts = accountRepo.GetAlivePlayers();

            if (gaId != null)
            {
                accounts = accounts.AsQueryable().Where(x => x.GaId == gaId);
            }

            if (agentId != null)
            {
                accounts = accounts.AsQueryable().Where(x => x.AgentId == agentId);
            }

            return accounts.Count();
        }

        /// <summary>
        /// Set the account info for data
        /// </summary>
        /// <param name="data"></param>
        public void SetAccountInfo<T>(ref List<T> data)
        {
            var accounts = accountRepo.GetList();

            foreach (var row in data)
            {
                SetAccountProperties(row, accounts);
            }
        }

        private void SetAccountProperties<T>(T row, IEnumerable<Account> accounts)
        {
            var account = GetAccount(row, accounts);
            if (account == null) return;

            var rowType = row.GetType();

            SetCommonProperties(row, account, rowType);

            SetExtraProperties(row, account, rowType);

            if (row is EVCashoutLog evCashoutLog)
            {
                var nicknameProperty = rowType.GetProperty("Nickname");
                var clientUidProperty = rowType.GetProperty("ClientUid");

                if (nicknameProperty != null)
                    nicknameProperty.SetValue(row, account.Nickname);

                if (clientUidProperty != null)
                    clientUidProperty.SetValue(row, account.ClientUid);
            }
        }

        private Account GetAccount<T>(T row, IEnumerable<Account> accounts)
        {
            if (row is HostProfitLog masterProfitLog)
                return accounts.FirstOrDefault(x => x.Uid == masterProfitLog.Uid);

            if (row is RoundSeatLog roundSeatLog)
                return accounts.FirstOrDefault(x => x.ClientUid == roundSeatLog.ClientUid);

            if (row is EVCashoutLog evCashoutLog)
                return accounts.FirstOrDefault(x => x.Uid == evCashoutLog.Uid);

            if (row is StoreTradeLog shopEarnings)
                return accounts.FirstOrDefault(x => x.Uid == shopEarnings.Uid);

            return null;
        }

        private void SetCommonProperties<T>(T row, Account account, Type rowType)
        {
            // 客戶帳號
            var accountProperty = rowType.GetProperty("Account");
            if (accountProperty != null)
                accountProperty.SetValue(row, account.ClientAccount);
        }

        private void SetExtraProperties<T>(T row, Account account, Type rowType)
        {
            var propertyMappings = new Dictionary<Type, Action>
            {
                {
                    typeof(EVCashoutLog), () =>
                    {
                        SetPropertyValue(row, "Nickname", account.Nickname);
                        SetPropertyValue(row, "ClientUid", account.ClientUid);
                    }
                },
                {
                    typeof(HostProfitLog), () =>
                    {
                        SetPropertyValue(row, "Nickname", account.Nickname);
                    }
                },
                {
                    typeof(StoreTradeLog), () =>
                    {
                        SetPropertyValue(row, "Nickname", account.Nickname);
                    }
                }
            };

            if (propertyMappings.TryGetValue(row.GetType(), out var action))
            {
                action();
            }
        }

        private void SetPropertyValue<T>(T obj, string propertyName, object value)
        {
            var property = obj.GetType().GetProperty(propertyName);
            if (property != null && property.CanWrite)
            {
                property.SetValue(obj, value);
            }
        }
    }
}