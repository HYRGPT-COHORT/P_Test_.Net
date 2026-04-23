using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ABCOnlineShopping.Exceptions
{
    public sealed class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        private readonly IHostEnvironment _env;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var traceId = httpContext.TraceIdentifier;

            var statusCode = StatusCodes.Status500InternalServerError;
            var title = "Server Error";
            var detail = "An unexpected error occurred.";

            if (exception is null)
            {
                await WriteProblemAsync(httpContext, traceId, statusCode, title, detail, cancellationToken);
                return true;
            }

            switch (exception)
            {
                // Custom app exceptions
                case AppException appEx:
                    statusCode = appEx.StatusCode;
                    title = string.IsNullOrWhiteSpace(appEx.Title) ? "Error" : appEx.Title;
                    detail = appEx.Message;
                    break;

                case ArgumentNullException ane:
                    statusCode = StatusCodes.Status400BadRequest;
                    title = "Bad Request";
                    detail = ane.Message;
                    break;

                case ArgumentException ae:
                    statusCode = StatusCodes.Status400BadRequest;
                    title = "Bad Request";
                    detail = ae.Message;
                    break;

                case FormatException fe:
                    statusCode = StatusCodes.Status400BadRequest;
                    title = "Bad Request";
                    detail = fe.Message;
                    break;

                case JsonException:
                    statusCode = StatusCodes.Status400BadRequest;
                    title = "Bad Request";
                    detail = "Request body JSON is invalid.";
                    break;

                case UnauthorizedAccessException uae:
                    statusCode = StatusCodes.Status401Unauthorized;
                    title = "Unauthorized";
                    detail = uae.Message;
                    break;

                case InvalidOperationException ioe:
                    statusCode = StatusCodes.Status400BadRequest;
                    title = "Bad Request";
                    detail = ioe.Message;
                    break;

                case KeyNotFoundException knf:
                    statusCode = StatusCodes.Status404NotFound;
                    title = "Not Found";
                    detail = knf.Message;
                    break;

                case DbUpdateConcurrencyException:
                    statusCode = StatusCodes.Status409Conflict;
                    title = "Conflict";
                    detail = "A concurrency conflict occurred.";
                    break;

                case DbUpdateException:
                    statusCode = StatusCodes.Status409Conflict;
                    title = "Conflict";
                    detail = "A database update error occurred.";
                    break;

                case NullReferenceException:
                    statusCode = StatusCodes.Status500InternalServerError;
                    title = "Server Error";
                    detail = "An unexpected error occurred.";
                    break;
            }

            if (string.IsNullOrWhiteSpace(detail))
            {
                detail = statusCode switch
                {
                    StatusCodes.Status400BadRequest => "Invalid request.",
                    StatusCodes.Status401Unauthorized => "Authentication is required.",
                    StatusCodes.Status404NotFound => "Resource not found.",
                    StatusCodes.Status409Conflict => "A conflict occurred.",
                    _ => "An unexpected error occurred."
                };
            }

            _logger.LogError(exception, "Unhandled exception. TraceId={TraceId}", traceId);

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path
            };

            problem.Extensions["traceId"] = traceId;

            if (_env.IsDevelopment())
            {
                problem.Extensions["exceptionType"] = exception.GetType().FullName;
            }

            if (exception is ArgumentNullException ane2 && !string.IsNullOrWhiteSpace(ane2.ParamName))
            {
                problem.Extensions["param"] = ane2.ParamName;
            }

            httpContext.Response.StatusCode = statusCode;
            await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);

            return true;
        }

        private static async Task WriteProblemAsync(
            HttpContext httpContext,
            string traceId,
            int statusCode,
            string title,
            string detail,
            CancellationToken cancellationToken)
        {
            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = string.IsNullOrWhiteSpace(detail) ? "An unexpected error occurred." : detail,
                Instance = httpContext.Request.Path
            };

            problem.Extensions["traceId"] = traceId;

            httpContext.Response.StatusCode = statusCode;
            await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        }
    }
}