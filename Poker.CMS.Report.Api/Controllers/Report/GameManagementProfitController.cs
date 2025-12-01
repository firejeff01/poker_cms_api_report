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
    /// Game Management Profit Controller
    /// </summary>
    /// <seealso cref="ControllerBase" />
    [Route("api/report/game-management-profit")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [SwaggerTag("遊戲商抽水報表")]
    [Module("game_management_profit")]
    [ServiceFilter(typeof(ModulePermissionFilter))]
    public class GameManagementProfitController(IProfitAppService appService) : ControllerBase
    {
        /// <summary>
        /// 取得遊戲商抽水報表
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(GameManagementProfitResponse))]
        public async Task<IActionResult> GetList([FromQuery] QueryGameManagementProfit query)
        {
            var data = await appService.GetListAsync<GameManagementProfitResponse, GameManagementProfit>(query);

            return Ok(data);
        }

        /// <summary>
        /// 下載 excel
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        //[HttpGet("excel")]
        //[OperationLog(OperationLogAction.Download)]
        //public async Task<IActionResult> Excel([FromQuery] QueryGameManagementProfitExcel query)
        //{
        //    string excelName = $"game-management-profit-{DateTime.Now.ToString("yyyyMMddHHmmssfff")}.xlsx";
        //    var stream = await appService.GetExcelFileAsync(query);
        //    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        //}
    }
}
