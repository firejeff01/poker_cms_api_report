namespace Poker.CMS.Report.Domain.Services.Migrate.Interface
{
    public interface IMigrateGameProportionService
    {
        Task MigrateRealtimeSummaryAsync();
        Task UpsertAsync();
    }
}
