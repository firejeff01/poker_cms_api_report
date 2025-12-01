namespace Poker.CMS.Report.Domain.Services.Interface
{
    public interface INotifyService
    {
        Task AlertAsync(Exception ex);
    }
}