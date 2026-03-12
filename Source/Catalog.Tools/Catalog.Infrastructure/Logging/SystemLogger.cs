using Catalog.Data.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Catalog.Infrastructure.Logging
{
    public class SystemLogger
    {
        #region Variables
        private readonly ISystemLogRepository _repository;
        private readonly IHttpContextAccessor _httpContext;
        #endregion

        #region Constructor
        public SystemLogger(ISystemLogRepository repository, IHttpContextAccessor httpContext)
        {
            _repository = repository;
            _httpContext = httpContext;
        }
        #endregion

        #region Public Methods
        public async Task LogAsync(
                            string level,
                            string module,
                            string entity,
                            string entityId,
                            string action,
                            string message,
                            string? additionalData = null)
        {
            var context = _httpContext.HttpContext;

            int? userId = null;
            string? email = null;

            if (context?.User?.Identity?.IsAuthenticated == true)
            {
                var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier);
                var emailClaim = context.User.FindFirst(ClaimTypes.Email);

                if (userIdClaim != null)
                    userId = int.Parse(userIdClaim.Value);

                email = emailClaim?.Value;
            }

            var ip = context?.Connection?.RemoteIpAddress?.ToString();

            await _repository.WriteLogAsync(
                                level,
                                module,
                                entity,
                                entityId,
                                action,
                                message,
                                additionalData,
                                userId,
                                email,
                                ip);
        }
        #endregion
    }
}
