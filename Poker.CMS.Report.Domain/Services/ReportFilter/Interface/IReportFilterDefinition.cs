using MongoDB.Driver;

namespace Poker.CMS.Report.Domain.Services.ReportFilter.Interface
{
    public interface IReportFilterDefinition<TDbModel, TFilter>
    {
        FilterDefinition<TDbModel> GetFilterDefinition(TFilter filter);
    }
}
