using System.Data;
using System.Reflection;

namespace Catalog.Infrastructure.Mapping
{
    public static class DataReaderMapper
    {
        #region Static Methods
        public static async Task<List<T>> MapToListAsync<T>(IDataReader reader)
            where T : new()
        {
            var results = new List<T>();

            var properties = typeof(T)
                                .GetProperties(BindingFlags.Public | BindingFlags.Instance);

            var columnNames = Enumerable.Range(0, reader.FieldCount)
                                        .Select(reader.GetName)
                                        .ToHashSet(StringComparer.OrdinalIgnoreCase);

            while (await ((System.Data.Common.DbDataReader)reader).ReadAsync())
            {
                var obj = new T();

                foreach (var prop in properties)
                {
                    if (!columnNames.Contains(prop.Name))
                        continue;

                    var value = reader[prop.Name];

                    if (value == DBNull.Value)
                        continue;

                    prop.SetValue(obj, value);
                }

                results.Add(obj);
            }

            return results;
        }

        public static async Task<T?> MapSingleAsync<T>(IDataReader reader)
            where T : new()
        {
            var list = await MapToListAsync<T>(reader);

            return list.FirstOrDefault();
        }
        #endregion
    }
}