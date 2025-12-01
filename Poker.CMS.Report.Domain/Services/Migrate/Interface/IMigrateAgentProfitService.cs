namespace Poker.CMS.Report.Domain.Services.Migrate.Interface
{
    public interface IMigrateAgentProfitService
    {
        Task MigrateRoundErrorList(long startId, DateTime endTime);
    }
}
