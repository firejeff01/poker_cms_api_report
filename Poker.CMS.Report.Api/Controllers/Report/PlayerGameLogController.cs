using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.OperationLog;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Filters;
using Poker.CMS.Report.Api.Models.Api.Request.PlayerGameLog;
using Poker.CMS.Report.Api.Models.Api.Response.PlayerGameLog;
using Swashbuckle.AspNetCore.Annotations;

namespace Poker.CMS.Report.Api.Controllers.Report
{
    /// <summary>
    /// 玩家牌局記錄
    /// </summary>
    /// <param name="appService"></param>
    [Route("api/report/player-game-log")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [SwaggerTag("玩家牌局記錄")]
    [Module("play_game_log")]
    [ServiceFilter(typeof(ModulePermissionFilter))]
    public class PlayerGameLogController(IPlayerGameLogAppService appService) : ControllerBase
    {
        /// <summary>
        /// 下載 excel
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("excel")]
        [OperationLog(OperationLogAction.Download)]
        public async Task<IActionResult> Excel([FromQuery] QueryPlayerGameLogExcel query)
        {
            string excelName = $"play-game-log-{DateTime.Now:yyyyMMddHHmmssfff}.xlsx";
            var stream = await appService.GetExcelFileAsync(query);
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        }

        /// <summary>
        /// 取得玩家牌局記錄
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(PlayerGameLogResponse))]
        public async Task<IActionResult> GetList([FromQuery] QueryPlayerGameLog query)
        {
            var data = await appService.GetListAsync(query);
            return Ok(data);
        }

        /// <summary>
        /// 下載PDF
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("pdf")]
        [OperationLog(OperationLogAction.Download)]
        public async Task<IActionResult> PDF([FromQuery] QueryPlayerGameLogPDF query)
        {
            var pdfBytes = await appService.GetPDFAsync(query);
            string pdfName = $"player-game-log-{query.ClientUid}-{DateTime.Now:yyyyMMddHHmmss}.pdf";
            return File(pdfBytes, "application/pdf", pdfName);
        }
    }
}