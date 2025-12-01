namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    public interface IMigrationAppService
    {
        Task Migrate();
        Task UpdateSummaryLastMonthAsync();
        Task UpdateSummaryLastWeekAsync();
        Task UpdateSummaryYesterdayAsync();
    }
}