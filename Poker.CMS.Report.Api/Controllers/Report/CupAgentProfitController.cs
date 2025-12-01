using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.OperationLog;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Filters;
using Poker.CMS.Report.Api.Models.Api.Request.CupAgentProfit;
using Poker.CMS.Report.Api.Models.Api.Response.BetLog;
using Poker.CMS.Report.Api.Models.Api.Response.CupAgentProfit;
using Swashbuckle.AspNetCore.Annotations;

namespace Poker.CMS.Report.Api.Controllers.Report
{
    /// <summary>
    /// Agent Profit Controller
    /// </summary>
    /// <seealso cref="ControllerBase" />
    [Route("api/report/cup-agent-profit")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [SwaggerTag("賽事盈虧紀錄")]
    [Module("cup_agent_profit")]
    [ServiceFilter(typeof(ModulePermissionFilter))]
    public class CupAgentProfitController(
        ICupAgentProfitAppService appService
    ) : ControllerBase
    {

        /// <summary>
        /// 取得賽事盈虧紀錄
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(CupAgentProfitResponse))]
        public async Task<IActionResult> GetList([FromQuery] QueryCupAgentProfit query)
        {

			var data = await appService.GetListAsync(query);

			return Ok(data);
        }
    }
}
