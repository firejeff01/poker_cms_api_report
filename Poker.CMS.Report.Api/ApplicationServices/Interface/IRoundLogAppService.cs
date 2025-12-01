namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    public interface IRoundLogAppService
    {
        /// <summary>
        /// migrate data to mongodb
        /// </summary>
        /// <param name="endTime"></param>
        /// <returns></returns>
        Task<long> Migrate(DateTime endTime);
    }
}