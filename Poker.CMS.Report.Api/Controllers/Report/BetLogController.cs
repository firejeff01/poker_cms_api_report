using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.OperationLog;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Filters;
using Poker.CMS.Report.Api.Models.Api.Request.BetLog;
using Poker.CMS.Report.Api.Models.Api.Response.BetLog;
using Swashbuckle.AspNetCore.Annotations;

namespace Poker.CMS.Report.Api.Controllers.Report
{
    [Route("api/report/bet-log")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [SwaggerTag("投注記錄")]
    [Module("bet_log")]
    [ServiceFilter(typeof(ModulePermissionFilter))]
    public class BetLogController : ControllerBase
    {
        private readonly IBetLogAppService _appService;
        public BetLogController(IBetLogAppService betLogAppService)
        {
            _appService = betLogAppService;
        }

        /// <summary>
        /// 下載 excel
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("excel")]
        [OperationLog(OperationLogAction.Download)]
        public async Task<IActionResult> Excel([FromQuery] QueryBetLogExcel query)
        {
            string excelName = $"bet-log-{DateTime.Now.ToString("yyyyMMddHHmmssfff")}.xlsx";
            var file = await _appService.GetExcelFileAsync(query);
            return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        }

        /// <summary>
        /// 取得玩家投注記錄
        /// </summary>
        /// <returns></returns>
        [HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(BetLogResponse))]
        public async Task<ActionResult> GetList([FromQuery] QueryBetLog query)
        {
            var data = await _appService.GetListAsync(query);
            return Ok(data);
        }
    }
}
