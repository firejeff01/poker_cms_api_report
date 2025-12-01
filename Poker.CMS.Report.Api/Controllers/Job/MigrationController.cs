using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Report.Api.ApplicationServices.Interface;

namespace Poker.CMS.Report.Api.Controllers.Job
{
    [Route("job/migration")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "job")]
    public class MigrationController(IMigrationAppService appService) : ControllerBase
    {
        /// <summary>
        /// 批次搬資料到 MongoDB
        /// </summary>
        /// <returns>批次處理的最後一筆資料 id</returns>
        [HttpPost("migrate")]
        public async Task<ActionResult> Migrate()
        {
            await appService.Migrate();
            return Ok();
        }
    }
}
