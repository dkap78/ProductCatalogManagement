using Microsoft.Data.SqlClient;

namespace Catalog.Data.Context
{
    public class CatalogDbContext
    {
        private readonly string _connectionString;

        public CatalogDbContext(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<SqlConnection> CreateConnectionAsync()
        {
            var connection = new SqlConnection(_connectionString);

            await connection.OpenAsync();

            return connection;
        }
    }
}
