using Poker.CMS.Report.Api.Models.Api.Request.RoundSeatLog;
using Poker.CMS.Report.Api.Models.Api.Request.WinLossBehavior;
using Poker.CMS.Report.Api.Models.Api.Response.WinLossBehavior;

namespace Poker.CMS.Report.Api.ApplicationServices.Interface;

/// <summary>
/// 玩家牌局盈虧行為的應用服務
/// </summary>
public interface IWinLossBehaviorAppService
{
    /// <summary>
    /// 取得玩家牌局盈虧行為資料
    /// </summary>
    Task<WinLossBehaviorResponse> Get(QueryProfitForPlayer query);
}