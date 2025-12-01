using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Report.Api.ApplicationServices.Interface;

namespace Poker.CMS.Report.Api.Controllers.Job
{
    /// <summary>
    /// 玩家牌局記錄
    /// </summary>
    /// <param name="appService"></param>
    [Route("job/player-game-log")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "job")]
    public class PlayerGameLogController(IPlayerGameLogAppService appService) : ControllerBase
    {
        /// <summary>
        /// 更新今日的玩家牌局記錄跟牌局數
        /// </summary>
        /// <returns></returns>
        [HttpPost("update-today")]
        public async Task<IActionResult> UpdateToday()
        {
            try
            {
                var date = QueryDateMode.Today.GetStartTime();
                await appService.UpdateRoundCountFrom(date);
                await appService.UpdateFrom(date);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok();
        }
    }
}