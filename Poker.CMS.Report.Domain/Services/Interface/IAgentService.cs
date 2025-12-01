using Poker.CMS.Report.Domain.Models;

namespace Poker.CMS.Report.Domain.Services.Interface
{
    public interface IAgentService
    {
        List<Agent> GetAgents();

        Task<List<Agent>> GetAgentsAsync();

        List<GA> GetGAs();
    }
}