using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Filters;
using Poker.CMS.Report.Api.Models.Api.Request.WinLossBehavior;
using Poker.CMS.Report.Api.Models.Api.Response.WinLossBehavior;
using Swashbuckle.AspNetCore.Annotations;

namespace Poker.CMS.Report.Api.Controllers.Report
{
    /// <summary>
    /// 牌局盈虧行為
    /// </summary>
    [Route("api/report/win-loss-behavior")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [Module("win-loss-behavior")]
    //[ServiceFilter(typeof(ModulePermissionFilter))]
    [SwaggerTag("牌局盈虧行為")]
    public class WinLossBehaviorController(
        IWinLossBehaviorAppService appService
        ) : ControllerBase
    {
        private IWinLossBehaviorAppService _appService = appService;

        /// <summary>
        /// 取得玩家謀時段盈虧行為
        /// </summary>
        /// <returns></returns>
        [HttpGet("get")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(WinLossBehaviorResponse))]
        public async Task<ActionResult> Get([FromQuery] QueryProfitForPlayer query)
        {
            var data = await _appService.Get(query);
            return Ok(data);
        }
    }
}