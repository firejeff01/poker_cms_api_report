using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.OperationLog;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Filters;
using Poker.CMS.Report.Api.Models.Api.Request.ProfitLog;
using Poker.CMS.Report.Api.Models.Api.Response.ProfitLog;
using Swashbuckle.AspNetCore.Annotations;

namespace Poker.CMS.Report.Api.Controllers.Report
{
    [Route("api/report/profit-log")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [SwaggerTag("其他營收記錄")]
    [Module("profit_log")]
    [ServiceFilter(typeof(ModulePermissionFilter))]
    public class ProfitLogController(IProfitLogAppService appService) : ControllerBase
    {
        private readonly IProfitLogAppService _appService = appService;


        /// <summary>
        /// 取得營收記錄
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(ProfitLogResponse))]
        public async Task<ActionResult> GetList([FromQuery] QueryProfitLog query)
        {
            var data = await _appService.GetList(query);

            return Ok(data);
        }

        /// <summary>
        /// 下載 excel
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("excel")]
        [OperationLog(OperationLogAction.Download)]
        public async Task<IActionResult> Excel([FromQuery] QueryProfitLogExcel query)
        {
            string excelName = $"profit-log-{DateTime.Now.ToString("yyyyMMddHHmmssfff")}.xlsx";
            var file = await _appService.GetExcelFileAsync(query);
            return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        }
    }
}