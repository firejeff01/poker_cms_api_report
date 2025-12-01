using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.OperationLog;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Filters;
using Poker.CMS.Report.Api.Models.Api.Request.CupPlayerProfit;
using Poker.CMS.Report.Api.Models.Api.Response.CupPlayerProfit;
using Swashbuckle.AspNetCore.Annotations;

namespace Poker.CMS.Report.Api.Controllers.Report
{
    /// <summary>
    /// Player Profit Controller
    /// </summary>
    /// <seealso cref="ControllerBase" />
    [Route("api/report/cup-player-profit")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [SwaggerTag("個人盈虧紀錄")]
    [Module("cup_player_profit")]
    [ServiceFilter(typeof(ModulePermissionFilter))]
    public class CupPlayerProfitController(
        ICupPlayerProfitAppService appService
    ) : ControllerBase
    {

        /// <summary>
        /// 取得個人盈虧紀錄
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(CupPlayerProfitResponse))]
        public async Task<IActionResult> GetList([FromQuery] QueryCupPlayerProfit query)
        {
            var data = await appService.GetListAsync(query);

            return Ok(data);
        }
    }
}
