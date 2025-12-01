using Poker.CMS.Report.Domain.Services.Interface;

namespace Poker.CMS.Report.Api.Middlewares
{
    public class CurrentUserMiddleware
    {
        private readonly RequestDelegate _next;
        public CurrentUserMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext ctx, ICurrentUserService userSvc)
        {
            await userSvc.InitializeAsync(ctx.User);
            await _next(ctx);
        }
    }
}
