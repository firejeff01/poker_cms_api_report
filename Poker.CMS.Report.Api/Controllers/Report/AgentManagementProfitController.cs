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
    /// Agent Management Profit Controller
    /// </summary>
    /// <seealso cref="ControllerBase" />
    [Route("api/report/agent-management-profit")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [SwaggerTag("代理商抽水報表")]
    [Module("agent_management_profit")]
    [ServiceFilter(typeof(ModulePermissionFilter))]
    public class AgentManagementProfitController(IProfitAppService appService) : ControllerBase
    {
        /// <summary>
        /// 取得代理商抽水報表
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(AgentManagementProfitResponse))]
        public async Task<IActionResult> GetList([FromQuery] QueryAgentManagementProfit query)
        {
            var data = await appService.GetListAsync<AgentManagementProfitResponse, AgentManagementProfit>(query);

            return Ok(data);
        }

        /// <summary>
        /// 下載 excel
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        //[HttpGet("excel")]
        //[OperationLog(OperationLogAction.Download)]
        //public async Task<IActionResult> Excel([FromQuery] QueryAgentManagementProfitExcel query)
        //{
        //    string excelName = $"agent-management-profit-{DateTime.Now.ToString("yyyyMMddHHmmssfff")}.xlsx";
        //    var stream = await appService.GetExcelFileAsync(query);
        //    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        //}
    }
}
