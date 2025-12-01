using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Common.Interface;
using Poker.CMS.Report.Domain.Services.Interface;

namespace Poker.CMS.Report.Domain.Services
{
    public class NotifyService : INotifyService
    {
        private readonly INotifier _notifier;

        public NotifyService(INotifier notifier)
        {
            _notifier = notifier;
        }

        public async Task AlertAsync(Exception ex)
        {
            var message = ex.GetMessage();

            await _notifier.SendAsync(message, ChatGroupId.System);
        }
    }
}