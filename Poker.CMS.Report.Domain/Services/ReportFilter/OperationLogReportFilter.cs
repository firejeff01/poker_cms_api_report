using MongoDB.Driver;
using Poker.CMS.Common.OperationLog;
using Poker.CMS.Report.Domain.DTOs.OperationLog;
using Poker.CMS.Report.Domain.Services.ReportFilter.Interface;

namespace Poker.CMS.Report.Domain.Services.ReportFilter
{
    public class OperationLogReportFilter : IReportFilterDefinition<OperationLog, Filter>
    {
        public FilterDefinition<OperationLog> GetFilterDefinition(Filter filter)
        {
            var filterBuilder = Builders<OperationLog>.Filter;

            var filters = filterBuilder.Gte(x => x.CreateTime, filter.StartDateTime) &
                          filterBuilder.Lte(x => x.CreateTime, filter.EndDateTime);

            if (!string.IsNullOrEmpty(filter.Module))
            {
                filters &= filterBuilder.Eq(x => x.Module, filter.Module);
            }

            if (filter.Action != null)
            {
                filters &= filterBuilder.Eq(x => x.Action, filter.Action);
            }

            if (filter.CreateUserName != null)
            {
                filters &= filterBuilder.Eq(x => x.CreateUserName, filter.CreateUserName);
            }

            return filters;
        }
    }
}