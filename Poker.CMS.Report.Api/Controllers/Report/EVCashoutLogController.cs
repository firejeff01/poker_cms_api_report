using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.OperationLog;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Filters;
using Poker.CMS.Report.Api.Models.Api.Request.EVCashoutLog;
using Poker.CMS.Report.Api.Models.Api.Response.EVCashoutLog;
using Swashbuckle.AspNetCore.Annotations;

namespace Poker.CMS.Report.Api.Controllers.Report
{
    [Route("api/report/ev-cashout-record")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [SwaggerTag("EV返現記錄")]
    [Module("ev_cashout_record")]
    [ServiceFilter(typeof(ModulePermissionFilter))]
    public class EVCashoutLogController(IEVCashoutLogAppService service, ILogger<EVCashoutLogController> logger) : ControllerBase
    {
        private readonly IEVCashoutLogAppService _service = service;
        private readonly ILogger<EVCashoutLogController> _logger = logger;

        /// <summary>
        /// 取得EV返現記錄
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(EVCashoutLogResponse))]
        public async Task<ActionResult<EVCashoutLogResponse>> GetList([FromQuery] QueryEVCashoutLog query)
        {
            var data = await _service.GetList(query);

            return Ok(data);
        }

        /// <summary>
        /// 下載 excel
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("excel")]
        [OperationLog(OperationLogAction.Download)]
        public async Task<IActionResult> Excel([FromQuery] QueryEVCashoutLogExcel query)
        {
            string excelName = $"ev-cashout-record-{DateTime.Now.ToString("yyyyMMddHHmmssfff")}.xlsx";
            var file = await _service.GetExcelFile(query);
            return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        }
    }
}