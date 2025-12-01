using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Filters;
using Poker.CMS.Report.Api.Models.Api.Request.PlayerBalanceLog;
using Poker.CMS.Report.Api.Models.Api.Response.PlayerGameLog;
using Swashbuckle.AspNetCore.Annotations;

namespace Poker.CMS.Report.Api.Controllers.Report
{
    [Route("api/report/player-balance-log")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [SwaggerTag("玩家錢包餘額異動記錄")]
    [Module("player_member_management")]
    [ServiceFilter(typeof(ModulePermissionFilter))]
    public class PlayerBalanceLogController : ControllerBase
    {
        private readonly IPlayerBalanceLogAppService _appService;

        public PlayerBalanceLogController(IPlayerBalanceLogAppService appService)
        {
            _appService = appService;
        }

        /// <summary>
        /// 取得玩家錢包餘額異動記錄
        /// </summary>
        /// <returns></returns>
        [HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(PlayerGameLogResponse))]
        public async Task<IActionResult> GetList([FromQuery] QueryPlayerBalanceLog query)
        {
            var data = await _appService.GetList(query);

            return Ok(data);
        }
    }
}