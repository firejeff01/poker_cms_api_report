using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    /// <summary>
    /// Default Migrate Data Provider (搬檔行為是從 mySQL 原資料搬到 mongoDB 可以用這個，若要寫入額外資料則自行實作 IMigrateDataProviderEndTime)
    /// </summary>
    /// <typeparam name="TSource"></typeparam>
    /// <typeparam name="TDestination"></typeparam>
    /// <param name="repo"></param>
    /// <param name="mapper"></param>
    /// <param name="settings"></param>
    /// <param name="mongoDb"></param>
    public class MigrateDataProviderDefault<TSource, TDestination>(
        IMigrateDataRepository<TSource> repo,
        IMapper mapper,
        IOptions<AppSettings> settings,
        IMongoDbRepository mongoDb
        ) : IMigrateDataProviderEndTime<TDestination> where TDestination : IDbModel
    {
        private readonly DateTime _migrationDefaultStartTime = ((QueryDateMode)Enum.Parse(typeof(QueryDateMode), settings.Value.Migration.DefaultStartTime)).GetStartTime();

        public virtual async Task<IEnumerable<TDestination>> GetBatchListAsync(long startId, int batchSize, DateTime endTime)
        {
            return mapper.Map<IEnumerable<TDestination>>(await repo.GetListAsync(startId, batchSize, endTime));
        }

        public virtual async Task<long> GetStartIdAsync()
        {
            var collection = mongoDb.GetCollection<TDestination>();

            var pipeline = new[]
            {
                new BsonDocument("$sort", new BsonDocument("pk", -1)),
                new BsonDocument("$limit", 1)
            };

            var result = collection.Aggregate<BsonDocument>(pipeline);

            var document = result.FirstOrDefault();

            if (document == null)
            {
                return await repo.GetStartIdAsync(_migrationDefaultStartTime);
            }
            long startId = (long)document["pk"];

            startId++;
            return startId;
        }

        public virtual async Task<int> GetTotalCountAsync(long startId, DateTime endTime)
        {
            return await repo.CountAsync(startId, endTime);
        }
    }
}