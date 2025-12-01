using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.OperationLog;
using Swashbuckle.AspNetCore.Annotations;

namespace Poker.CMS.Report.Api.Controllers.Internal
{
    [Route("api/report/internal/operation-log")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "internal")]
    [SwaggerTag("操作記錄")]
    public class OperationLogController : ControllerBase
    {
        private readonly IOperationLogRepository _repo;

        public OperationLogController(IOperationLogRepository repo)
        {
            _repo = repo;
        }

        [HttpPost("insert")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功")]
        public async Task<IActionResult> Insert([FromBody] OperationLog request)
        {
            await _repo.InsertAsync(request);
            return Ok();
        }
    }
}