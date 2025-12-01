using MongoDB.Driver;
using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.Services.ReportFactory.Interface
{
    public interface IFilterDefinitionFactory<TDbModel, TFilter>
    where TDbModel : class
    where TFilter : class, IReportFilter
    {
        FilterDefinition<TDbModel> GetFilterDefinition(TFilter filter);
    }
}