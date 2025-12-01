using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Filters;
using Poker.CMS.Report.Api.Models.Api.Request.AgentManagement;
using Poker.CMS.Report.Api.Models.Api.Response.AgentManagement;
using Swashbuckle.AspNetCore.Annotations;

namespace Poker.CMS.Report.Api.Controllers.Report
{
    /// <summary>
    /// Agent Management Ev Cash Controller
    /// </summary>
    /// <seealso cref="ControllerBase" />
    [Route("api/report/agent-management-ev-cash")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [SwaggerTag("代理商 EV-Cash")]
    [Module("agent_management_ev_cash")]
    [ServiceFilter(typeof(ModulePermissionFilter))]
    public class AaentManagementEvCashController(IEvCashAppService appService) : ControllerBase
    {
        /// <summary>
        /// 取得代理商EV-Cash報表
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(AgentManagementEvCashResponse))]
        public async Task<IActionResult> GetList([FromQuery] QueryAgentManagementEvCash query)
        {
            var data = await appService.GetListAsync<AgentManagementEvCashResponse, AgentManagementEvCash>(query);
            return Ok(data);
        }

        /// <summary>
        /// 下載 excel
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        //[HttpGet("excel")]
        //[OperationLog(OperationLogAction.Download)]
        //public async Task<IActionResult> Excel([FromQuery] QueryAgentManagementEvCashExcel query)
        //{
        //    string excelName = $"agent-management-ev-cash-{DateTime.Now.ToString("yyyyMMddHHmmssfff")}.xlsx";
        //    var stream = await appService.GetExcelFileAsync(query);
        //    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        //}
    }
}
