using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.OperationLog;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Filters;
using Poker.CMS.Report.Api.Models.Api.Request.DepositLog;
using Poker.CMS.Report.Api.Models.Api.Response.DepositLog;
using Swashbuckle.AspNetCore.Annotations;

namespace Poker.CMS.Report.Api.Controllers.Report
{
    /// <summary>
    /// 代理商保證金
    /// </summary>
    [Route("api/report/deposit-log")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [SwaggerTag("代理保證金異動記錄")]
    [Module("deposit_log")]
    [ServiceFilter(typeof(ModulePermissionFilter))]
    public class DepositLogController(IDepositLogAppService appService) : ControllerBase
    {
        /// <summary>
        /// 下載 excel
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("excel")]
        [OperationLog(OperationLogAction.Download)]
        public async Task<IActionResult> Excel([FromQuery] QueryDepositLogExcel query)
        {
            string excelName = $"deposit-log-{DateTime.Now.ToString("yyyyMMddHHmmssfff")}.xlsx";
            var file = await appService.GetExcelFileAsync(query);
            return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        }

        /// <summary>
        /// 取得代理商保證金異動記錄
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(DepositLogResponse))]
        public async Task<IActionResult> GetList([FromQuery] QueryDepositLog query)
        {
            var data = await appService.GetList(query);
            return Ok(data);
        }

        /// <summary>
        /// 下載PDF
        /// </summary>
        /// <param name="id"></param>
        /// <param name="lang"></param>
        /// <returns></returns>
        [HttpGet("pdf")]
        [OperationLog(OperationLogAction.Download)]
        public async Task<IActionResult> PDF([FromQuery] string id)
        {
            var pdfBytes = await appService.GetPDF(id);
            return File(pdfBytes, "application/pdf", $"deposit-log-{id}-{DateTime.Now:yyyyMMddHHmmss}.pdf");
        }
    }
}