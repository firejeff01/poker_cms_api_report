namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    public interface IAgentProfitAppService
    {
        Task Migrate(DateTime endTime);
    }
}
