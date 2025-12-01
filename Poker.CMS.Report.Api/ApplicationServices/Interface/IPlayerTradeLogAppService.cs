using Poker.CMS.Report.Api.Models.Api.Request.PlayerTradeLog;
using Poker.CMS.Report.Api.Models.Api.Response.PlayerTradeLog;

namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    /// <summary>
    /// 玩家交易記錄 App Service
    /// </summary>
    public interface IPlayerTradeLogAppService
    {
        /// <summary>
        /// 取得玩家餘額異動紀錄列表 V2
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        Task<PlayerTradeLogResponse> GetListAsync(QueryPlayerTradeLog query);

        /// <summary>
        /// 取得特定 Cause 選項清單
        /// </summary>
        IEnumerable<PlayerTradeLogCause> GetCauseSelect();
    }
}