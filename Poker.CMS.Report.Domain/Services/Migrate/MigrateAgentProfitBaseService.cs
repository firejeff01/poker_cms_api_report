using Microsoft.Extensions.Logging;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Texas.Interface;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    public class MigrateAgentProfitBaseService(
        IRoundLogRepository roundLogRepo,
        IAgentService agentService,
        IAccountService accountService,
        ILogger<MigrateAgentProfitBaseService> _logger) : IMigrateAgentProfitBaseService
    {
        public IEnumerable<AgentProfitOld> SetMigrateExtraInfo(IEnumerable<AgentProfitOld> data)
        {
            var roundIds = data.Select(x => x.RoundId).Distinct().ToList();
            var rounds = roundLogRepo.GetList(roundIds);

            var agents = agentService.GetAgents();
            var gas = agentService.GetGAs();

            var uids = data
                    .Select(x => x.Uid)
                    .Where(uid => uid.HasValue)     // Remove null values
                    .Select(uid => uid.Value)       // Convert to long
                    .Distinct()
                    .ToList();
            List<Models.Account> accounts = new List<Models.Account>();

            if (uids.Any())
            {
                accounts = accountService.GetListByUid(uids);
            }

            foreach (var item in data)
            {
                var agent = agents.First(x => x.Id == item.AgentId);
                var ga = gas.First(x => x.Id == agent.GaId);

                var round = rounds.FirstOrDefault(x => x.RoundId == item.RoundId);
                if (round == null)
                {
                    var msg = $"RoundId: {item.RoundId} 不存在 _texas.round_log";
                    _logger.LogWarning(msg);
                }
                else
                {
                    item.SeaType = (Common.Enums.SeaType?)round.SeaType;
                    item.TableType = round.IsPublic;
                }

                item.AgentName = agent.AgentName;
                item.CompanyName = agent.CompanyName;

                item.GaId = agent.GaId;
                item.GaName = ga.Name;
                item.GaCompanyName = ga.CompanyName;

                item.AgentSplit = item.IncomeSplit;

                //item.SplitGold = item.GASplitGold + item.AgentSplitGold;

                if (item.Uid != null)
                {
                    item.Account = accounts.First(x => x.Uid == item.Uid).ClientAccount;
                }
            }
            return data;
        }
    }
}