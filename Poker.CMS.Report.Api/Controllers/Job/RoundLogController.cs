using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Api.Controllers.Job
{
    [Route("job/round-log")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "job")]
    public class RoundLogController(IRoundLogAppService appService, IOptions<AppSettings> settings) : ControllerBase
    {
        /// <summary>
        /// 批次搬資料到 MongoDB
        /// </summary>
        /// <returns>資料筆數</returns>
        [HttpPost("migrate")]
        public async Task<IActionResult> Migrate()
        {
            var endTime = DateTime.Now.MigrationEndTime(settings.Value.Migration.RunEveryMinutes);
            var count = await appService.Migrate(endTime);
            return Ok(count);
        }
    }
}