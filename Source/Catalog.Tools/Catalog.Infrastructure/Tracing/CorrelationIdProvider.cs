using Microsoft.AspNetCore.Http;

namespace Catalog.Infrastructure.Tracing
{
    public class CorrelationIdProvider
    {
        private readonly IHttpContextAccessor _context;

        public CorrelationIdProvider(IHttpContextAccessor context)
        {
            _context = context;
        }

        public string Get()
        {
            return _context.HttpContext?.TraceIdentifier
                   ?? Guid.NewGuid().ToString();
        }
    }
}
