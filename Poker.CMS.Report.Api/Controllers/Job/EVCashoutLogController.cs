using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Api.Controllers.Job
{
    [Route("job/ev-cashout-record")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "job")]
    public class EVCashoutLogController(IEVCashoutLogAppService service, IEVEarningsAppService serviceNew, IOptions<AppSettings> settings) : ControllerBase
    {
        private readonly IEVCashoutLogAppService _service = service;
        private readonly IEVEarningsAppService _serviceNew = serviceNew;

        /// <summary>
        /// 新報表-批次搬資料到 MongoDB
        /// </summary>
        /// <returns>批次處理的最後一筆資料 id</returns>
        [HttpPost("migrate-new")]
        public async Task<ActionResult> MigrateNew()
        {
            var startTime = DateTime.Now;
            var endTime = startTime.MigrationEndTime(settings.Value.Migration.RunEveryMinutes);
            await _serviceNew.Migrate(endTime);
            return Ok();
        }

        /// <summary>
        /// 批次搬資料到 MongoDB
        /// </summary>
        /// <returns>批次處理的最後一筆資料 id</returns>
        [HttpPost("migrate")]
        public async Task<ActionResult> Migrate()
        {
            var startTime = DateTime.Now;
            var endTime = startTime.MigrationEndTime(settings.Value.Migration.RunEveryMinutes);
            var count = await _service.Migrate(endTime);
            return Ok(count);
        }

        /// <summary>
        /// 更新上個月的彙總資料
        /// </summary>
        /// <returns></returns>
        [HttpPost("update-summary-last-month")]
        public async Task<IActionResult> UpdateSummaryLastMonth()
        {
            await _service.UpdateSummaryLastMonthAsync();
            return Ok();
        }

        /// <summary>
        /// 更新上週的彙總資料
        /// </summary>
        /// <returns></returns>
        [HttpPost("update-summary-last-week")]
        public async Task<IActionResult> UpdateSummaryLastWeek()
        {
            await _service.UpdateSummaryLastWeekAsync();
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