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
    /// Agent Management Shop Controller
    /// </summary>
    /// <seealso cref="ControllerBase" />
    [Route("api/report/agent-management-shop")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [SwaggerTag("代理商商城報表")]
    [Module("agent_management_shop")]
    [ServiceFilter(typeof(ModulePermissionFilter))]
    public class AgentManagementShopController(IShopAppService appService) : ControllerBase
    {
        /// <summary>
        /// 取得總代理商城報表
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(AgentManagementShopResponse))]
        public async Task<IActionResult> GetList([FromQuery] QueryAgentManagementShop query)
        {
            var data = await appService.GetListAsync<AgentManagementShopResponse, AgentManagementShop>(query);
            return Ok(data);
        }

        /// <summary>
        /// 下載 excel
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        //[HttpGet("excel")]
        //[OperationLog(OperationLogAction.Download)]
        //public async Task<IActionResult> Excel([FromQuery] QueryAgentManagementShopExcel query)
        //{
        //    string excelName = $"agent-management-shop-{DateTime.Now.ToString("yyyyMMddHHmmssfff")}.xlsx";
        //    var stream = await appService.GetExcelFileAsync(query);
        //    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        //}
    }
}
