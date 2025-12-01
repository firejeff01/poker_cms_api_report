using Poker.CMS.Common.OperationLog;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;

namespace Poker.CMS.Report.Infrastructure.Repositories.MongoDB
{
    public class OperationLogRepository : IOperationLogRepository
    {
        private readonly IMongoDbRepository _mongoDb;

        public OperationLogRepository(IMongoDbRepository mongoDb)
        {
            _mongoDb = mongoDb;
        }

        public async Task InsertAsync(OperationLog log)
        {
            try
            {
                var collection = _mongoDb.GetCollection<OperationLog>();
                await collection.InsertOneAsync(log);
            }
            catch (Exception ex)
            {
                // Handle exception (e.g., log it)
                throw new Exception("Error inserting operation log", ex);
            }
        }
    }
}