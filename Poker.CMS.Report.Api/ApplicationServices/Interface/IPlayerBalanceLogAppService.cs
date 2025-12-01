using Poker.CMS.Report.Api.Models.Api.Request.PlayerBalanceLog;
using Poker.CMS.Report.Api.Models.Api.Response.PlayerBalanceLog;

namespace Poker.CMS.Report.Api.ApplicationServices.Interface
{
    /// <summary>
    /// 玩家錢包餘額異動記錄 App Service
    /// </summary>
    public interface IPlayerBalanceLogAppService
    {
        /// <summary>
        /// 取得玩家餘額異動紀錄列表 V2
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        Task<PlayerBalanceLogResponse> GetList(QueryPlayerBalanceLog query);
    }
}