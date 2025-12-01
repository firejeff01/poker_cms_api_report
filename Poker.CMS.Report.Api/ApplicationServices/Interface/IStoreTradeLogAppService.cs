using Poker.CMS.Report.Api.Models.Api.Request.StoreTradeLog;
using Poker.CMS.Report.Api.Models.Api.Response.StoreTradeLog;

namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    public interface IStoreTradeLogAppService
    {
        Task<long> Migrate(DateTime endTime);

        Task UpdateSummaryLastMonthAsync();

        Task UpdateSummaryLastWeekAsync();

        Task UpdateSummaryYesterdayAsync();

        Task<StoreTradeLogResponse> GetList(QueryStoreTradeLog condition);

        Task<StoreTradeLogResponseForAgent> GetListForAgent(QueryStoreTradeLogForAgent condition);
    }
}