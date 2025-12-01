using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request.Dashboard;
using Poker.CMS.Report.Api.Models.Api.Response.Dashboard;
using Swashbuckle.AspNetCore.Annotations;

namespace Poker.CMS.Report.Api.Controllers.Report
{
    [Route("api/report/dashboard")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [SwaggerTag("儀表板")]
    public class DashboardController : ControllerBase
    {
        private IDashboardAppService _service;

        public DashboardController(IDashboardAppService service)
        {
            _service = service;
        }

        /// <summary>
        /// 取得儀表版記錄
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(DashboardResponse))]
        public async Task<ActionResult<DashboardResponse>> GetList([FromQuery] QueryDashboard query)
        {
            var data = await _service.GetList(query);

            return Ok(data);
        }
    }
}