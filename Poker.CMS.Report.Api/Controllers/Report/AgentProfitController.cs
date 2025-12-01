using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.OperationLog;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Filters;
using Poker.CMS.Report.Api.Models.Api.Request.AgentProfit;
using Poker.CMS.Report.Api.Models.Api.Response.AgentProfit;
using Swashbuckle.AspNetCore.Annotations;

namespace Poker.CMS.Report.Api.Controllers.Report
{
    /// <summary>
    /// Agent Profit Controller
    /// </summary>
    /// <seealso cref="ControllerBase" />
    [Route("api/report/agent-profit")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [SwaggerTag("代理盈虧記錄")]
    [Module("agent_profit_log")]
    [ServiceFilter(typeof(ModulePermissionFilter))]
    public class AgentProfitController(IAgentProfitOldAppService appService) : ControllerBase
    {
        /// <summary>
        /// 下載 excel
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("excel")]
        [OperationLog(OperationLogAction.Download)]
        public async Task<IActionResult> Excel([FromQuery] QueryAgentProfitExcel query)
        {
            string excelName = $"agent-profit-{DateTime.Now.ToString("yyyyMMddHHmmssfff")}.xlsx";
            var stream = await appService.GetExcelFileAsync(query);
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        }

        /// <summary>
        /// 取得代理盈虧紀錄
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(AgentProfitResponse))]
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
            return File(pdfBytes, "application/pdf", $"agent-profit-{id}-{DateTime.Now:yyyyMMddHHmmss}.pdf");
        }
    }
}
