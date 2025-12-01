using Poker.CMS.Report.Api.Services.Interface;

namespace Poker.CMS.Report.Api.Services.Infrastructure
{
    public class RequestContext : IRequestContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public RequestContext(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public CancellationToken CancellationToken =>
            _httpContextAccessor.HttpContext?.RequestAborted ?? CancellationToken.None;
    }
}
