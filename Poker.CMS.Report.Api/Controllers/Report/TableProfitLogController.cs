using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Filters;
using Poker.CMS.Report.Api.Models.Api.Request.TableProfitLog;
using Poker.CMS.Report.Api.Models.Api.Response.TableProfitLog;
using Swashbuckle.AspNetCore.Annotations;

namespace Poker.CMS.Report.Api.Controllers.Report
{
    [Route("api/report/table-profit-log")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [SwaggerTag("牌桌盈虧記錄")]
    [Module("table_profit_log")]
    [ServiceFilter(typeof(ModulePermissionFilter))]
    public class TableProfitLogController(ITableProfitLogAppService service, ILogger<TableProfitLogController> logger) : ControllerBase
    {
        private readonly ITableProfitLogAppService _service = service;
        private readonly ILogger<TableProfitLogController> _logger = logger;

        /// <summary>
        /// 取得牌桌盈虧記錄
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(TableProfitLogResponse))]
        public async Task<ActionResult<TableProfitLogResponse>> GetList([FromQuery] QueryTableProfitLog query)
        {
            var data = await _service.GetList(query);

            return Ok(data);
        }
    }
}