using Microsoft.Extensions.Localization;
using Poker.CMS.Common.Exceptions;
using Poker.CMS.Report.Api.Exceptions.Interface;
using Poker.CMS.Report.Api.Models.Api.Response;
using Poker.CMS.Report.Domain.Services.Interface;
using System.Net;
using System.Text.Json;

namespace Poker.CMS.Report.Api.Exceptions
{
    /// <summary>
    /// 集中的例外處理器
    /// </summary>
    public class ExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<ExceptionHandler> _logger;

        private IStringLocalizer _localizer;

        private readonly INotifyService _notifyService;

        public ExceptionHandler(
            ILogger<ExceptionHandler> logger,
            IWebHostEnvironment environment,
            IStringLocalizer localizer,
            IConfiguration configuration,
            INotifyService notifyService)
        {
            _logger = logger;
            _localizer = localizer;
            _notifyService = notifyService;
        }

        public async Task<(HttpStatusCode statusCode, string content)> HandleExceptionAsync(Exception exception)
        {
            var statusCode = HttpStatusCode.InternalServerError; // 500 if unexpected

            var errorResponse = new BaseResponse
            {
                Result = false,
            };

            switch (exception)
            {
                case BadRequestException:
                    statusCode = HttpStatusCode.BadRequest;
                    errorResponse.Msg = _localizer[exception.Message];
                    break;

                case UnauthorizedAccessException:
                    statusCode = HttpStatusCode.Unauthorized;
                    errorResponse.Msg = _localizer[exception.Message];
                    break;

                case EmptyException:
                    statusCode = HttpStatusCode.NoContent;
                    errorResponse.Msg = _localizer[exception.Message];
                    break;

                case DbOperationException:
                    statusCode = HttpStatusCode.InternalServerError;
                    errorResponse.Msg = _localizer["db_error"];
                    await _notifyService.AlertAsync(exception);
                    break;

                case HttpRequestException:
                    statusCode = ((HttpRequestException)exception).StatusCode ?? HttpStatusCode.BadGateway;
                    errorResponse.Msg = _localizer[exception.Message];
                    await _notifyService.AlertAsync(exception);
                    break;

                default:
                    await _notifyService.AlertAsync(exception);
                    _logger.LogError(exception, "Unhandled exception occurred.");
                    break;
            }

            var result = JsonSerializer.Serialize(errorResponse);

            return (statusCode, result);
        }
    }
}