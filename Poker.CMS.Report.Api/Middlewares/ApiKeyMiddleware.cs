namespace Poker.CMS.Report.Api.Middlewares
{
    /// <summary>
    /// internal API Key Middleware
    /// </summary>
    public class ApiKeyMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;

        public ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.ToString().ToLower();

            // 限制僅檢查某些 internal API 路由
            if (path.StartsWith("/api/report/internal"))
            {
                if (!context.Request.Headers.TryGetValue("X-Api-Key", out var extractedApiKey))
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("API Key is missing");
                    return;
                }

                var configuredApiKey = _configuration["ApiKeys:InternalApiKey"];
                if (!string.Equals(extractedApiKey, configuredApiKey))
                {
                    context.Response.StatusCode = 403;
                    await context.Response.WriteAsync("Invalid API Key");
                    return;
                }
            }

            await _next(context);
        }
    }

}
