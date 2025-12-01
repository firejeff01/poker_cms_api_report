using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Attributes;
using Swashbuckle.AspNetCore.Annotations;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request.PlayerTradeLog;
using Poker.CMS.Report.Api.Models.Api.Response.PlayerTradeLog;
using Poker.CMS.Report.Api.Filters;

namespace Poker.CMS.Report.Api.Controllers.Report
{
    /// <summary>
    /// 玩家交易記錄
    /// </summary>
    [Route("api/report/player-trade-log")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [SwaggerTag("玩家交易記錄")]
    [Module("player_transaction_records")]
    [ServiceFilter(typeof(ModulePermissionFilter))]
    public class PlayerTradeLogController(IPlayerTradeLogAppService appService) : ControllerBase
    {
        private readonly IPlayerTradeLogAppService _appService = appService;

        /// <summary>
		/// 取得玩家交易記錄
		/// </summary>
		/// <returns></returns>
		[HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(PlayerTradeLogResponse))]
        public async Task<IActionResult> GetList([FromQuery] QueryPlayerTradeLog query)
        {
            var data = await _appService.GetListAsync(query);

            return Ok(data);
        }

        /// <summary>
        /// 取得特定 Cause 選項清單
        /// </summary>
        /// <returns></returns>
        [HttpGet("cause-category")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(IEnumerable<PlayerTradeLogCause>))]
        public IActionResult GetCauseSelect()
        {
            var data = _appService.GetCauseSelect();

            return Ok(data);
        }
    }
}