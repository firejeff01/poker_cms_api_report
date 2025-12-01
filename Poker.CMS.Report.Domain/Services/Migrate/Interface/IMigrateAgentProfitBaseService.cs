using Poker.CMS.Report.Infrastructure.Entities.MongoDB;

namespace Poker.CMS.Report.Domain.Services.Migrate.Interface
{
    public interface IMigrateAgentProfitBaseService
    {
        IEnumerable<AgentProfitOld> SetMigrateExtraInfo(IEnumerable<AgentProfitOld> data);
    }
}