using Catalog.Data.Context;
using Catalog.Infrastructure.Mapping;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Catalog.Data.StoredProcedure
{
    public class StoredProcedureExecutor
    {
        private readonly CatalogDbContext _context;

        public StoredProcedureExecutor(CatalogDbContext context)
        {
            _context = context;
        }

        public async Task<int> ExecuteAsync(string procedureName, SqlParameter[] parameters)
        {
            using var connection = await _context.CreateConnectionAsync();

            using var command = new SqlCommand(procedureName, connection);

            command.CommandType = CommandType.StoredProcedure;

            if (parameters != null)
                command.Parameters.AddRange(parameters);

            return await command.ExecuteNonQueryAsync();
        }

        public async Task<List<T>> QueryAsync<T>(string procedureName, SqlParameter[] parameters) where T : new()
        {
            using var connection = await _context.CreateConnectionAsync();

            using var command = new SqlCommand(procedureName, connection);

            command.CommandType = CommandType.StoredProcedure;

            if (parameters != null)
                command.Parameters.AddRange(parameters);

            using var reader = await command.ExecuteReaderAsync();

            return await DataReaderMapper.MapToListAsync<T>(reader);
        }

        public async Task<T?> QuerySingleAsync<T>(string procedureName, SqlParameter[] parameters)
            where T : new()
        {
            using var connection = await _context.CreateConnectionAsync();

            using var command = new SqlCommand(procedureName, connection);

            command.CommandType = CommandType.StoredProcedure;

            if (parameters != null)
                command.Parameters.AddRange(parameters);

            using var reader = await command.ExecuteReaderAsync();

            return await DataReaderMapper.MapSingleAsync<T>(reader);
        }
    }
}