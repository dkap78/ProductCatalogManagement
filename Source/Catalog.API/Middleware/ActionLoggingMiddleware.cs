using Catalog.Infrastructure.Logging;

namespace Catalog.API.Middleware
{
    public class ActionLoggingMiddleware
    {
        #region Variables
        private readonly RequestDelegate _next;
        #endregion

        #region Constructor
        public ActionLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        #endregion

        #region Public Methods
        public async Task InvokeAsync(HttpContext context, SystemLogger logger)
        {
            var path = context.Request.Path.ToString();
            var method = context.Request.Method;

            await logger.LogAsync(
                            "Info",
                            "API",
                            "Request",
                            "",
                            method,
                            $"Request {method} {path}");

            await _next(context);
        }
        #endregion
    }
}
