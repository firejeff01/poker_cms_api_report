using MongoDB.Driver;
using Poker.CMS.Report.Domain.DTOs.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;

namespace Poker.CMS.Report.Domain.Services.Report.Interface
{
    public interface IRoundCountService
    {
        Task<int> GetAsync(ISummaryFilter filter);
        FilterDefinition<RoundCount> GetFilterDefinition(ISummaryFilter filter);
    }
}