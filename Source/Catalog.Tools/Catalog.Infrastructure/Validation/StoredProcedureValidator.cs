using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Protocols;

namespace Catalog.Infrastructure.Validation
{
    public class StoredProcedureValidator
    {
        private readonly string _connectionString;

        public StoredProcedureValidator(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task ValidateAsync(IEnumerable<string> procedures)
        {
            using var connection = new SqlConnection(_connectionString);

            await connection.OpenAsync();

            foreach (var procedure in procedures)
            {
                var command = new SqlCommand(
                                    "SELECT COUNT(*) FROM sys.objects WHERE type='P' AND name=@name",
                                    connection);

                command.Parameters.AddWithValue("@name", procedure);

                var exists = (int)await command.ExecuteScalarAsync();

                if (exists == 0)
                    throw new Exception($"Stored procedure missing: {procedure}");
            }
        }
    }
}