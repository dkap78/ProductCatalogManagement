using Microsoft.Extensions.Configuration;

namespace Catalog.Infrastructure.Validation
{
    public static class ConfigurationValidator
    {
        public static void Validate(IConfiguration config)
        {
            if (string.IsNullOrWhiteSpace(config.GetConnectionString("DefaultConnection")))
                throw new Exception("Missing DB connection string");

            if (string.IsNullOrWhiteSpace(config["Jwt:Key"]))
                throw new Exception("Missing JWT key");
        }
    }
}
