using System.Net;

namespace Poker.CMS.Report.Api.Exceptions.Interface
{
    public interface IExceptionHandler
    {
        Task<(HttpStatusCode statusCode, string content)> HandleExceptionAsync(Exception exception);
    }
}
