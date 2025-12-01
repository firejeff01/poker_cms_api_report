using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.OperationLog;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Filters;
using Poker.CMS.Report.Api.Models.Api.Request.PlayerTransfer;
using Poker.CMS.Report.Api.Models.Api.Response.PlayerTransfer;
using Swashbuckle.AspNetCore.Annotations;

namespace Poker.CMS.Report.Api.Controllers.Report
{
    /// <summary>
    /// 玩家上下分記錄 (玩家轉帳記錄)
    /// </summary>
    /// <param name="appService"></param>
    [Route("api/report/player-transfer")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [SwaggerTag("玩家上下分記錄")]
    [Module("agent_balance_log")]
    [ServiceFilter(typeof(ModulePermissionFilter))]
    public class PlayerTransferController(IPlayerTransferAppService appService) : ControllerBase
    {
        private readonly IPlayerTransferAppService _appService = appService;

        /// <summary>
        /// 下載 excel
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("excel")]
        [OperationLog(OperationLogAction.Download)]
        public async Task<ActionResult> Excel([FromQuery] QueryPlayerTransferExcel query)
        {
            string excelName = $"agent-transfer-{DateTime.Now.ToString("yyyyMMddHHmmssfff")}.xlsx";
            var stream = await _appService.GetExcelFileAsync(query);
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        }

        /// <summary>
        /// 取得玩家上下分記錄
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(PlayerTransferResponse))]
        public async Task<ActionResult> GetList([FromQuery] QueryPlayerTransfer query)
        {
            var data = await _appService.GetList(query);
            return Ok(data);
        }

        /// <summary>
        /// 下載 PDF
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("pdf")]
        [OperationLog(OperationLogAction.Download)]
        public async Task<ActionResult> PDF([FromQuery] string id)
        {
            var pdfBytes = await _appService.GetPDF(id);
            return File(pdfBytes, "application/pdf", $"agent-transfer-{id}-{DateTime.Now.ToString("yyyyMMddHHmmss")}.pdf");
        }
    }
}