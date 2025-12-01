using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.OperationLog;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Filters;
using Poker.CMS.Report.Api.Models.Api.Request.RoundSeatLog;
using Poker.CMS.Report.Api.Models.Api.Response;
using Poker.CMS.Report.Api.Models.Api.Response.RoundSeatLog;
using Swashbuckle.AspNetCore.Annotations;

namespace Poker.CMS.Report.Api.Controllers.Report
{
    /// <summary>
    /// 牌局座位記錄
    /// </summary>
    /// <param name="appService"></param>
    [Route("api/report/round-seat-log")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [Module("game_win_loss_record")]
    [ServiceFilter(typeof(ModulePermissionFilter))]
    [SwaggerTag("牌局座位記錄")]
    public class RoundSeatLogController(
        IRoundSeatLogAppService appService
        ) : ControllerBase
    {
        private IRoundSeatLogAppService _appService = appService;

        /// <summary>
        /// 下載 excel
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("excel")]
        [OperationLog(OperationLogAction.Download)]
        public async Task<IActionResult> Excel([FromQuery] QueryRoundSeatLogExcel query)
        {
            string excelName = $"round-seat-log-{DateTime.Now.ToString("yyyyMMddHHmmssfff")}.xlsx";
            var file = await _appService.GetExcelFileAsync(query);
            return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        }

        /// <summary>
        /// 取得牌局座位記錄
        /// </summary>
        /// <returns></returns>
        [HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(RoundSeatLogResponse))]
        public async Task<ActionResult> GetList([FromQuery] QueryRoundSeatLog query)
        {
            var data = await _appService.GetListAsync(query);
     
            return Ok(data);
        }

        /// <summary>
        /// 下載PDF (玩家牌局第2層也用同一支)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("pdf")]
        [OperationLog(OperationLogAction.Download)]
        public async Task<ActionResult> PDF([FromQuery] string id)
        {
            var pdfBytes = await _appService.GetPDF(id);
            return File(pdfBytes, "application/pdf", $"round-seat-log-{id}-{DateTime.Now.ToString("yyyyMMddHHmmss")}.pdf");
        }

        /// <summary>
        /// 取得牌局明細
        /// </summary>
        /// <param name="round_id">牌局id</param>
        /// <returns></returns>
        [HttpGet("detail")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(BaseResponseGeneric<Models.Api.Response.RoundSeatLogDetail.Main>))]
        public async Task<ActionResult> GetDetail([FromQuery] string round_id)
        {
            var data = await _appService.GetDetailAsync(round_id);
            return Ok(data);
        }
    }
}