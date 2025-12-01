using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Report.Api.ApplicationServices.Interface;

namespace Poker.CMS.Report.Api.Controllers.Job
{
    [Route("job/player-total-profit-log")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "job")]
    public class PlayerTotalProfitLogController(IPlayerTotalProfitLogAppService appService) : ControllerBase
    {
        IPlayerTotalProfitLogAppService _appService = appService;

        /// <summary>
        /// 搬資料到 MongoDB
        /// </summary>
        /// <returns></returns>
        [HttpPost("migrate")]
        public async Task<ActionResult> Migrate()
        {
            await _appService.Migrate();
            return Ok();
        }
    }
}
