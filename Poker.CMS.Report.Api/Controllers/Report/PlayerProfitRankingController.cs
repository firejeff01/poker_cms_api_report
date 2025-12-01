using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Attributes;
using Swashbuckle.AspNetCore.Annotations;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request.AgentProfit;
using Poker.CMS.Report.Api.Models.Api.Response.GAProfit;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.OperationLog;
using Poker.CMS.Report.Api.Filters;
using Microsoft.AspNetCore.Http.Timeouts;
using Poker.CMS.Report.Api.Models.Api.Request.PlayerProfitRanking;
using Poker.CMS.Report.Api.Models.Api.Response.PlayerProfitRanking;

namespace Poker.CMS.Report.Api.Controllers.Report
{
    /// <summary>
    /// 玩家營利排行
    /// </summary>
    [Route("api/report/player-profit-ranking")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [SwaggerTag("玩家營利排行")]
    [Module("player_profit_ranking")]
    [ServiceFilter(typeof(ModulePermissionFilter))]
    public class PlayerProfitRankingController(IPlayerProfitRankingAppService appService) : ControllerBase
    {
        /// <summary>
        /// 下載 excel
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("excel")]
        [OperationLog(OperationLogAction.Download)]
        [RequestTimeout("00:20:00")]
        public async Task<IActionResult> Excel([FromQuery] QueryPlayerProfitRankingExcel query)
        {
            string excelName = $"player-profit-rnaking-{DateTime.Now.ToString("yyyyMMddHHmmssfff")}.xlsx";
            var stream = await appService.GetExcelFileAsync(query);
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        }

        /// <summary>
        /// 取得玩家營利排行
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(PlayerProfitRankingResponse))]
        public async Task<IActionResult> GetList([FromQuery] QueryPlayerProfitRanking query)
        {
            var data = await appService.GetListAsync(query);
            return Ok(data);
        }
    }
}