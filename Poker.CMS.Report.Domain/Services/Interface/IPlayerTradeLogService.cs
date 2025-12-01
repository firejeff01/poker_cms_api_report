using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Domain.Services.Interface
{
    public interface IPlayerTradeLogService
    {
        List<GoldCause> GetTradeGoldCauseList();
    }
}