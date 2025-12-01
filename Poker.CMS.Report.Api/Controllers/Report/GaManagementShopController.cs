using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Filters;
using Poker.CMS.Report.Api.Models.Api.Request.GaManagement;
using Poker.CMS.Report.Api.Models.Api.Response.GaManagement;
using Swashbuckle.AspNetCore.Annotations;

namespace Poker.CMS.Report.Api.Controllers.Report
{
    /// <summary>
    /// Ga Management Shop Controller
    /// </summary>
    /// <seealso cref="ControllerBase" />
    [Route("api/report/ga-management-shop")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [SwaggerTag("總代理商城報表")]
    [Module("ga_management_shop")]
    [ServiceFilter(typeof(ModulePermissionFilter))]
    public class GaManagementShopController(IShopAppService appService) : ControllerBase
    {
        /// <summary>
        /// 取得總代理商城報表
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(GaManagementShopResponse))]
        public async Task<IActionResult> GetList([FromQuery] QueryGaManagementShop query)
        {
            var data = await appService.GetListAsync<GaManagementShopResponse, GaManagementShop>(query);
            return Ok(data);
        }

        /// <summary>
        /// 下載 excel
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        //[HttpGet("excel")]
        //[OperationLog(OperationLogAction.Download)]
        //public async Task<IActionResult> Excel([FromQuery] QueryGaManagementShopExcel query)
        //{
        //    string excelName = $"ga-management-shop-{DateTime.Now.ToString("yyyyMMddHHmmssfff")}.xlsx";
        //    var stream = await appService.GetExcelFileAsync(query);
        //    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        //}
    }
}
