namespace Catalog.Core.DTOs.Catalog
{
    public class CatalogQueryRequest
    {
        #region Properties
        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 20;

        public string? Search { get; set; }

        public string? Status { get; set; }
        #endregion
    }
}