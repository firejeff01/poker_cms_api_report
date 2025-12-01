using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Api.Controllers.Job
{
    [Route("job/deposit-log")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "job")]
    public class DepositLogController : ControllerBase
    {
        private readonly IDepositLogAppService _appService;
        private readonly IOptions<AppSettings> _settings;

        public DepositLogController(
            IDepositLogAppService appService,
            IOptions<AppSettings> settings)
        {
            _appService = appService;
            _settings = settings;
        }

        /// <summary>
        /// migrate to MongoDB
        /// </summary>
        /// <returns>批次處理的最後一筆資料 id</returns>
        [HttpPost("migrate")]
        public async Task<IActionResult> Migrate()
        {
            var startTime = DateTime.Now;
            var endTime = startTime.MigrationEndTime(_settings.Value.Migration.RunEveryMinutes);
            var maxId = await _appService.Migrate(endTime);
            return Ok(maxId);
        }

        /// <summary>
        /// 更新上個月的彙總資料
        /// </summary>
        /// <returns></returns>
        [HttpPost("update-summary-last-month")]
        public async Task<IActionResult> UpdateSummaryLastMonth()
        {
            await _appService.UpdateSummaryLastMonthAsync();
            return Ok();
        }

        /// <summary>
        /// 更新上週的彙總資料
        /// </summary>
        /// <returns></returns>
        [HttpPost("update-summary-last-week")]
        public async Task<IActionResult> UpdateSummaryLastWeek()
        {
            await _appService.UpdateSummaryLastWeekAsync();
            return Ok();
        }

        /// <summary>
        /// 更新昨日的彙總資料
        /// </summary>
        /// <returns></returns>
        [HttpPost("update-summary-yesterday")]
        public async Task<IActionResult> UpdateSummaryYesterday()
        {
            await _appService.UpdateSummaryYesterdayAsync();
            return Ok();
        }
    }
}