using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Domain.Services.Migrate.Interface
{
    public interface IMigrateProcessorEndTime<TModel> where TModel : IDbModel
    {
        Task<(long StartId, long RecordCount)> MigrateListAsync(DateTime endTime);
    }
}
