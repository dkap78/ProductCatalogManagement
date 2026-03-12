using Catalog.Core.Common;
using Catalog.Data.Repositories.Interface;
using Catalog.Infrastructure.Logging;
using System.Net;
using System.Text.Json;

namespace Catalog.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, SystemLogger logger)
        {
            try
            {
                await _next(context);
            } catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

                await logger.LogAsync(
                                "Error",
                                "API",
                                "Exception",
                                "",
                                "UnhandledException",
                                ex.Message,
                                ex.StackTrace);

                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";
                var response = ApiResponse<string>.Fail("Internal server error");

                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
        }
    }
}
