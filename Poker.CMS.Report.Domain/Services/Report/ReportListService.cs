using Poker.CMS.Report.Domain.DTOs.Interface;
using Poker.CMS.Report.Domain.Helpers.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Poker.CMS.Report.Domain.Services.ReportFactory.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;

namespace Poker.CMS.Report.Domain.Services.Report
{
    public class ReportListService<TDbModel, TFilter>
        : BaseReportListService<TDbModel, TFilter>, IReportListService<TDbModel, TFilter>
        where TDbModel : class, IReportId
        where TFilter : class, IReportFilter, new()
    {
        private readonly IFilterDefinitionFactory<TDbModel, TFilter> _reportFactory;

        public ReportListService(
            IMongoDbRepository mongoRepo,
            IFilterDefinitionFactory<TDbModel, TFilter> reportFactory,
            IMongoQueryHelper<TDbModel> sortService)
            : base(mongoRepo, sortService)
        {
            _reportFactory = reportFactory;
        }

        public async Task<(IEnumerable<TDbModel> list, long totalCount)> GetListAsync(TFilter queryFilter)
        {
            var filterDefinition = _reportFactory.GetFilterDefinition(queryFilter);
            return await GetListInternalAsync(queryFilter, filterDefinition);
        }
    }
}