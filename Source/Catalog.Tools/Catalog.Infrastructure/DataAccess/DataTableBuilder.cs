using System.Data;
using System.Reflection;

namespace Catalog.Infrastructure.DataAccess
{
    public static class DataTableBuilder
    {
        #region Static Methods
        public static DataTable Build<T>(IEnumerable<T> items)
        {
            var table = new DataTable(typeof(T).Name);

            var properties = typeof(T)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var prop in properties)
            {
                var type = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

                table.Columns.Add(prop.Name, type);
            }

            foreach (var item in items)
            {
                var row = table.NewRow();

                foreach (var prop in properties)
                {
                    var value = prop.GetValue(item) ?? DBNull.Value;

                    row[prop.Name] = value;
                }

                table.Rows.Add(row);
            }

            return table;
        }
        #endregion
    }
}