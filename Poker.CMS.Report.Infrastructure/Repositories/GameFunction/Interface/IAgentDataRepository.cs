using Poker.CMS.Report.Infrastructure.Entities.MongoDB;

namespace Poker.CMS.Report.Infrastructure.Repositories.GameFunction.Interface
{
    public interface IAgentDataRepository
    {
        IEnumerable<AgentMargin> GetList();
    }
}
