namespace Poker.CMS.Report.Domain.Services.Migrate.Interface
{
    public interface IMigrateTableProfitLogService
    {
        Task MigrateAsync(DateTime startDateTime);
    }
}
