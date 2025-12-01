namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    public interface IEVEarningsAppService
    {
        Task Migrate(DateTime endTime);
    }
}
