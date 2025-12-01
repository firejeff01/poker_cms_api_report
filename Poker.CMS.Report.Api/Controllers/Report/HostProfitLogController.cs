using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Filters;
using Poker.CMS.Report.Api.Models.Api.Request.HostProfitLog;
using Poker.CMS.Report.Api.Models.Api.Response.HostProfitLog;
using Swashbuckle.AspNetCore.Annotations;

namespace Poker.CMS.Report.Api.Controllers.Report
{
    [Route("api/report/host-profit")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [SwaggerTag("房主分成記錄")]
    [Module("master_profit")]
    [ServiceFilter(typeof(ModulePermissionFilter))]
    public class HostProfitLogController : ControllerBase
    {
        private IHostProfitLogAppService _service;

        public HostProfitLogController(IHostProfitLogAppService service)
        {
            _service = service;
        }

        /// <summary>
        /// 取得房主分成記錄
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(HostProfitLogResponse))]
        public async Task<ActionResult<HostProfitLogResponse>> GetList([FromQuery] QueryHostProfitLog query)
        {
            var data = await _service.GetList(query);

            return Ok(data);
        }
    }
}