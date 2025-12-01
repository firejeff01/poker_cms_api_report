namespace Poker.CMS.Report.Domain.Services.Migrate.Interface
{
    public interface IMigrateDashboardService
    {
        Task MigrateRealtimeSummaryAsync();
        Task UpsertAsync();
    }
}
