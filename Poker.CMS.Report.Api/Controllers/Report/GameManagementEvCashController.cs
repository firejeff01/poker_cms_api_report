using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Filters;
using Poker.CMS.Report.Api.Models.Api.Request.GameManagement;
using Poker.CMS.Report.Api.Models.Api.Response.GameManagement;
using Swashbuckle.AspNetCore.Annotations;

namespace Poker.CMS.Report.Api.Controllers.Report
{
    /// <summary>
    /// Game Management Ev Cash Controller
    /// </summary>
    /// <seealso cref="ControllerBase" />
    [Route("api/report/game-management-ev-cash")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [SwaggerTag("遊戲商 EV-Cash")]
    [Module("game_management_ev_cash")]
    [ServiceFilter(typeof(ModulePermissionFilter))]
    public class GameManagementEvCashController(IEvCashAppService appService) : ControllerBase
    {
        /// <summary>
        /// 取得遊戲商EV-Cash報表
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(GameManagementEvCashResponse))]
        public async Task<IActionResult> GetList([FromQuery] QueryGameManagementEvCash query)
        {
            var data = await appService.GetListAsync<GameManagementEvCashResponse, GameManagementEvCash>(query);
            return Ok(data);
        }

        /// <summary>
        /// 下載 excel
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        //[HttpGet("excel")]
        //[OperationLog(OperationLogAction.Download)]
        //public async Task<IActionResult> Excel([FromQuery] QueryGameManagementEvCashExcel query)
        //{
        //    string excelName = $"game-management-ev-cash-{DateTime.Now.ToString("yyyyMMddHHmmssfff")}.xlsx";
        //    var stream = await appService.GetExcelFileAsync(query);
        //    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        //}
    }
}
