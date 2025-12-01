using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Report.Api.ApplicationServices.Interface;

namespace Poker.CMS.Report.Api.Controllers.Job
{
    [Route("job/dashboard")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "job")]
    public class DashboardController : ControllerBase
    {
        private IDashboardAppService _service;
        private ILogger<DashboardController> _logger;

        public DashboardController(IDashboardAppService service, ILogger<DashboardController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// 更新當日統計資料
        /// </summary>
        /// <returns>批次處理的最後一筆資料 id</returns>
        [HttpPost("migrate")]
        public async Task<ActionResult> Migrate()
        {
            await _service.Migrate();

            return Ok();
        }

        /// <summary>
        /// 更新昨日的彙總資料
        /// </summary>
        /// <returns></returns>
        [HttpPost("update-summary-yesterday")]
        public async Task<IActionResult> UpdateSummaryYesterday()
        {
            await _service.UpdateSummaryYesterdayAsync();
            return Ok();
        }
    }
}
