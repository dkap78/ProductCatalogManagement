using Microsoft.Data.SqlClient;
using System.Reflection;

namespace Catalog.Infrastructure.DataAccess
{
    public static class SqlParameterBuilder
    {
        #region Static Methods
        public static SqlParameter[] Build(object source)
        {
            if (source == null)
                return Array.Empty<SqlParameter>();

            var parameters = new List<SqlParameter>();

            var properties = source
                                .GetType()
                                .GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var prop in properties)
            {
                var value = prop.GetValue(source);

                parameters.Add(new SqlParameter($"@{prop.Name}", value ?? DBNull.Value));
            }

            return parameters.ToArray();
        }

        public static SqlParameter Create(string name, object? value)
        {
            return new SqlParameter($"@{name}", value ?? DBNull.Value);
        }

        public static SqlParameter[] Combine(params SqlParameter[][] parameterGroups)
        {
            return parameterGroups.SelectMany(p => p).ToArray();
        }
        
        public static SqlParameter CreateTableParameter(string name, object table, string typeName)
        {
            return new SqlParameter($"@{name}", table)
            {
                SqlDbType = System.Data.SqlDbType.Structured,
                TypeName = typeName
            };
        }
        #endregion
    }
}