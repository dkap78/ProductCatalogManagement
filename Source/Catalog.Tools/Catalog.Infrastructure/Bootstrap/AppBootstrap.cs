using Catalog.Infrastructure.Validation;
using Microsoft.Extensions.Configuration;

namespace Catalog.Infrastructure.Bootstrap
{
    public static class AppBootstrap
    {
        public static void Initialize(IConfiguration config)
        {
            ConfigurationValidator.Validate(config);
        }
    }
}
