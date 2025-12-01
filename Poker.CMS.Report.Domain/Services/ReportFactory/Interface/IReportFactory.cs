using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.Services.ReportFactory.Interface
{
    public interface IReportFactory<TReport, TFilter, TSummaryData> : IFilterDefinitionFactory<TReport, TFilter>
    where TReport : class
    where TFilter : class, IReportFilter, ISummaryFilter
    where TSummaryData : class

    {
        bool CanRetrieveSummaryFromMongoDB(TFilter filter);

        Task<TSummaryData> GetAggregatedSummaryAsync(TFilter filter);
    }
}