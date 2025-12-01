using IExceptionHandler = Poker.CMS.Report.Api.Exceptions.Interface.IExceptionHandler;

namespace Poker.CMS.Report.Api.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IExceptionHandler _exceptionHandler;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            IExceptionHandler exceptionHandler)
        {
            _next = next;
            _exceptionHandler = exceptionHandler;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                var (statusCode, content) = await _exceptionHandler.HandleExceptionAsync(ex);

                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)statusCode;

                await context.Response.WriteAsync(content);
            }
        }
    }
}
