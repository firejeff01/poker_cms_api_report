using MySqlX.XDevAPI.Common;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using DbModel = Poker.CMS.Report.Infrastructure.Entities.MongoDB;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    /// <summary>
    /// RoundLogAppService
    /// </summary>
    /// <param name="migrateProcessor"></param>
    public class RoundLogAppService(IMigrateProcessorEndTime<DbModel.RoundLog> migrateProcessor) : IRoundLogAppService
    {
        /// <summary>
        /// Migrate data to MongoDb
        /// </summary>
        /// <param name="endTime"></param>
        /// <returns>資料筆數</returns>
        public async Task<long> Migrate(DateTime endTime)
        {
            var result = await migrateProcessor.MigrateListAsync(endTime);

            return result.RecordCount;
        }
    }
}