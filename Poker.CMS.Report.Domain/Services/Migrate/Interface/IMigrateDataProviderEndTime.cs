using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Domain.Services.Migrate.Interface
{
    public interface IMigrateDataProviderEndTime<TModel> where TModel : IDbModel
    {
        /// <summary>
        /// Get the start id for migration
        /// </summary>
        /// <returns></returns>
        Task<long> GetStartIdAsync();

        /// <summary>
        /// Get the list of data for migration
        /// </summary>
        /// <param name="startId"></param>
        /// <param name="batchSize"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        Task<IEnumerable<TModel>> GetBatchListAsync(long startId, int batchSize, DateTime endTime);

        /// <summary>
        /// Count the number of data for migration
        /// </summary>
        /// <param name="startId"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        Task<int> GetTotalCountAsync(long startId, DateTime endTime);
    }
}
