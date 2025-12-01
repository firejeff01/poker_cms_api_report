namespace Poker.CMS.Report.Api.Middlewares
{
    public class RequestTimeoutMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly TimeSpan _timeout;

        public RequestTimeoutMiddleware(RequestDelegate next, TimeSpan timeout)
        {
            _next = next;
            _timeout = timeout;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(context.RequestAborted);
            timeoutCts.CancelAfter(_timeout);

            var originalToken = context.RequestAborted;
            context.RequestAborted = timeoutCts.Token;

            try
            {
                await _next(context);
            }
            catch (OperationCanceledException) when (timeoutCts.IsCancellationRequested)
            {
                context.Response.StatusCode = StatusCodes.Status408RequestTimeout;
                await context.Response.WriteAsync("Request timed out.");
            }
            finally
            {
                // 還原原始 token
                context.RequestAborted = originalToken;
            }
        }
    }
}
