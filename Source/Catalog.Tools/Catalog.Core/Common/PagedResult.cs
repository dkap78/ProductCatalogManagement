namespace Catalog.Core.Common
{
    public class PagedResult<T>
    {
        #region Properties
        public IEnumerable<T> Items { get; set; } = new List<T>();

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int TotalRecords { get; set; }
        #endregion
    }
}
