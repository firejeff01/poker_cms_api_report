using AutoMapper;
using Poker.CMS.Common.Helpers.Interface;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Api.Interface;
using Agent = Poker.CMS.Report.Domain.Models.Agent;
using GA = Poker.CMS.Report.Domain.Models.GA;

namespace Poker.CMS.Report.Domain.Services
{
    public class AgentService(ICacheHelper cache, IAgentApiRepository agentRepo, IMapper mapper) : IAgentService
    {
        public async Task<List<Agent>> GetAgentsAsync()
        {
            return await cache.GetOrSetAsync("Agents", async () =>
            {
                var agents = await agentRepo.GetListAsync();
                return agents
                    .Select(x => new Agent(x.Id, x.AgentName, x.CompanyName, x.GaId, x.GaName, x.GaCompanyName))
                    .ToList();
            }, TimeSpan.FromMinutes(10));
        }

        public List<Agent> GetAgents()
        {
            return cache.GetOrSet("Agents", () =>
            {
                var agents = agentRepo.GetListAsync().Result;

                return agents
                    .Select(x => new Agent(
                        x.Id,
                        x.AgentName,
                        x.CompanyName,
                        x.GaId,
                        x.GaName,
                        x.GaCompanyName
                    ))
                    .ToList();
            }, TimeSpan.FromMinutes(10));
        }

        public List<GA> GetGAs()
        {
            var agents = GetAgents();
            var gaList = agents
                .GroupBy(x => x.GaId)
                .Select(x => new GA(x.Key, x.FirstOrDefault().GaName, x.FirstOrDefault().GaCompanyName))
                .ToList();
            return gaList;
        }
    }
}