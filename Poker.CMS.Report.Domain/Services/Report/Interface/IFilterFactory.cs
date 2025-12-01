using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.Services.Report.Interface
{
    public interface IFilterFactory<TFilter, TApiResponse>
                where TFilter : class, IGaAgentReportFilter
    {
        Task<TFilter> CreateAsync<TQuery>(TQuery query);

        TFilter CreateEndTimeNoLimit<TQuery>(TQuery query);
    }
}
