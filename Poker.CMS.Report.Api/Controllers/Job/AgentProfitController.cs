using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Api.Controllers.Job
{
    /// <summary>
    /// 代理盈虧
    /// </summary>
    /// <param name="appService"></param>
    /// <param name="settings"></param>
    [Route("job/agent-profit")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "job")]
    public class AgentProfitController(IAgentProfitOldAppService appService, IAgentProfitAppService appServiceNew, IOptions<AppSettings> settings) : ControllerBase
    {
        /// <summary>
        /// 新報表-批次搬資料到 MongoDB
        /// </summary>
        /// <returns>批次處理的最後一筆資料 id</returns>
        [HttpPost("migrate-new")]
        public ActionResult MigrateNew1()
        {
            var endTime = DateTime.Now.MigrationEndTime(settings.Value.Migration.RunEveryMinutes);
            appServiceNew.Migrate(endTime);
            return Ok();
        }

        /// <summary>
        /// 批次搬資料到 MongoDB
        /// </summary>
        /// <returns>批次處理的最後一筆資料 id</returns>
        [HttpPost("migrate")]
        public ActionResult Migrate()
        {
            var endTime = DateTime.Now.MigrationEndTime(settings.Value.Migration.RunEveryMinutes);
            appService.Migrate(endTime);
            return Ok();
        }

        /// <summary>
        /// 更新上個月的彙總資料
        /// </summary>
        /// <returns></returns>
        [HttpPost("update-last-month-summary")]
        public ActionResult UpdateLastMonthSummary()
        {
            appService.UpdateSummaryLastMonthAsync();
            return Ok();
        }

        /// <summary>
        /// 更新上週的彙總資料
        /// </summary>
        /// <returns></returns>
        [HttpPost("update-last-week-summary")]
        public async Task<IActionResult> UpdateLastWeekSummary()
        {
            await appService.UpdateSummaryLastWeekAsync();
            return Ok();
        }

        /// <summary>
        /// 更新昨日的彙總資料
        /// </summary>
        /// <returns></returns>
        [HttpPost("update-yesterday-summary")]
        public async Task<IActionResult> UpdateYesterdaySummary()
        {
            await appService.UpdateSummaryYesterdayAsync();
            return Ok();
        }
    }
}