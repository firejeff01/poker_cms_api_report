using Microsoft.AspNetCore.Mvc;

namespace Poker.CMS.Report.Api.Controllers
{
    [Route("api/report/test")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet("ip")]
        public IActionResult IP()
        {
            var forwardedFor = Request.Headers["X-Forwarded-For"].ToString();
            var remote = HttpContext.Connection.RemoteIpAddress?.ToString();
            return Ok(new
            {
                RawHeader = forwardedFor,
                ConnectionRemote = remote
            });
        }
    }
}
