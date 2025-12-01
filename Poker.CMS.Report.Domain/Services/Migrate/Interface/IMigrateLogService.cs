namespace Poker.CMS.Report.Domain.Services.Migrate.Interface
{
    public interface IMigrateLogService
    {
        Task WriteAsync(DateTime start, DateTime end);

        //Task<DateTime> GetLastMigrateCompleteTime();

        Task<DateTime> GetCachedGetLastMigrateCompleteTime();
    }
}