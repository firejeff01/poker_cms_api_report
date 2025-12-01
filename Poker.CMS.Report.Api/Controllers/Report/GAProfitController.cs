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
using System;

namespace Poker.CMS.Report.Api.Controllers.Report
{
    /// <summary>
    /// 總代理盈虧記錄
    /// </summary>
    [Route("api/report/ga-profit")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [SwaggerTag("總代理盈虧記錄")]
    [Module("ga_profit")]
    [ServiceFilter(typeof(ModulePermissionFilter))]
    public class GAProfitController(IGAProfitAppService appService, ILogger<GAProfitController> logger) : ControllerBase
    {
        /// <summary>
        /// 下載 excel
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("excel")]
        [OperationLog(OperationLogAction.Download)]
        [RequestTimeout("00:20:00")]
        public async Task<IActionResult> Excel([FromQuery] QueryAgentProfitExcel query)
        {
            string excelName = $"ga-profit-{DateTime.Now.ToString("yyyyMMddHHmmssfff")}.xlsx";
            var stream = await appService.GetExcelFileAsync(query);
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        }

        /// <summary>
        /// 取得總代理盈虧紀錄
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(GAProfitResponse))]
        public async Task<IActionResult> GetList([FromQuery] QueryAgentProfit query)
        {
            var data = await appService.GetListAsync(query);
            return Ok(data);
        }

        /// <summary>
        /// 下載PDF
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("pdf")]
        [OperationLog(OperationLogAction.Download)]
        public async Task<IActionResult> PDF([FromQuery] string id)
        {
            var pdfBytes = await appService.GetPDFAsync(id);
            return File(pdfBytes, "application/pdf", $"ga-profit-{id}-{DateTime.Now:yyyyMMddHHmmss}.pdf");
        }
    }
}