namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    public interface IShopEarningsAppService
    {
        Task Migrate(DateTime endTime);
    }
}
