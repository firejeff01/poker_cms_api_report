using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    public class MigrateProcessorEndTime<TModel>(
        ILogger<MigrateProcessorEndTime<TModel>> logger,
        IMigrateDataProviderEndTime<TModel> migrateDataProvider,
        IMongoDbRepository mongoDb,
        IOptions<AppSettings> settings)
        : IMigrateProcessorEndTime<TModel> where TModel : IDbModel

    {
        private readonly int _batchSize = settings.Value.Migration.BatchSize;

        /// <summary>
        /// Migrate List
        /// </summary>
        /// <param name="endTime">搬到這個時間的資料為止</param>
        /// <returns>搬檔資料筆數</returns>
        public async Task<(long StartId, long RecordCount)> MigrateListAsync(DateTime endTime)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            var startTime = DateTime.Now;
            var result = await RunMigrateListAsync(endTime);

            stopwatch.Stop();
            logger.LogWarning($"Execution Time for {typeof(TModel)}: {stopwatch.Elapsed.Seconds} s; start {startTime}; end {endTime}");

            return result;
        }

        /// <summary>
        /// Migrate List
        /// </summary>
        /// <param name="endTime"></param>
        /// <returns>搬檔資料筆數</returns>
        private async Task<(long StartId, long RecordCount)> RunMigrateListAsync(DateTime endTime)
        {
            var collection = mongoDb.GetCollection<TModel>();
            var startId = await migrateDataProvider.GetStartIdAsync();
            var initialStartId = startId;

            var recordCount = await migrateDataProvider.GetTotalCountAsync(startId, endTime);

            if (recordCount == 0)
            {
                return (initialStartId, recordCount);
            }

            var loop = (int)Math.Ceiling((double)recordCount / _batchSize);

            for (int i = 0; i < loop; i++)
            {
                IEnumerable<TModel> data;

                data = await migrateDataProvider.GetBatchListAsync(startId, _batchSize, endTime);

                if (!data.Any())
                {
                    break;
                }

                var options = new InsertManyOptions { IsOrdered = false };

                await collection.InsertManyAsync(data, options);

                startId = data.Max(x => x.Pk) + 1;
            }

            return (initialStartId, recordCount);
        }
    }
}