using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Filters;
using Poker.CMS.Report.Api.Models.Api.Request.OperationLog;
using Poker.CMS.Report.Api.Models.Api.Response;
using Poker.CMS.Report.Api.Models.Api.Response.OperationLog;
using Swashbuckle.AspNetCore.Annotations;

namespace Poker.CMS.Report.Api.Controllers.Report
{
    /// <summary>
    /// 操作記錄 API
    /// </summary>
    /// <seealso cref="ControllerBase" />
    [Route("api/report/operation-log")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [Module("operation_log")]
    [ServiceFilter(typeof(ModulePermissionFilter))]
    [SwaggerTag("操作記錄")]
    public class OperationLogController : ControllerBase
    {
        private readonly IOperationLogAppService _appService;

        public OperationLogController(IOperationLogAppService appService)
        {
            _appService = appService;
        }

        /// <summary>
        /// 取得操作記錄列表
        /// </summary>
        /// <returns></returns>
        [HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(BaseReportResponse<Record>))]
        public async Task<ActionResult> GetListAsync([FromQuery] Query query)
        {
            var result = await _appService.GetListAsync(query);
            return Ok(result);
        }
    }
}