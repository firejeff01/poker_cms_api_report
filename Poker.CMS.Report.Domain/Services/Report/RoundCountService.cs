using MongoDB.Driver;
using Poker.CMS.Report.Domain.DTOs.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;

namespace Poker.CMS.Report.Domain.Services.Report
{
    public class RoundCountService(IMongoDbRepository mongoRepo) : IRoundCountService
    {
        public FilterDefinition<RoundCount> GetFilterDefinition(ISummaryFilter filter)
        {
            var filterBuilder = Builders<RoundCount>.Filter;
            var filters = filterBuilder.Gte(x => x.StartDateTime, filter.StartDateTime) &
                          filterBuilder.Lte(x => x.EndDateTime, filter.EndDateTime);

            if (filter.AgentId != null)
            {
                filters &= filterBuilder.Eq(x => x.AgentId, filter.AgentId);
            }
            else if (filter.GaId != null)
            {
                filters &= filterBuilder.Eq(x => x.GaId, filter.GaId) & filterBuilder.Eq(x => x.AgentId, null);
            }
            else
            {
                filters &= filterBuilder.Eq(x => x.AgentId, null) & filterBuilder.Eq(x => x.GaId, null);
            }

            return filters;
        }

        public async Task<int> GetAsync(ISummaryFilter filter)
        {
            var collection = mongoRepo.GetCollection<RoundCount>();
            var matchFilter = GetFilterDefinition(filter);

            var find = await collection.FindAsync(matchFilter);

            var pipeline = new EmptyPipelineDefinition<RoundCount>()
              .Match(matchFilter)
              .Group(
                  r => 1,
                  g => new
                  {
                      Count = g.Sum(x => x.Count)
                  });

            var result = await collection.Aggregate(pipeline).FirstOrDefaultAsync();

            return result?.Count ?? 0;
        }
    }
}