using Poker.CMS.Common.Api.Response.Internal;

namespace Poker.CMS.Report.Infrastructure.Repositories.Api.Interface
{
    public interface IAgentApiRepository
    {
        Task<IEnumerable<Agent>> GetListAsync();
    }
}