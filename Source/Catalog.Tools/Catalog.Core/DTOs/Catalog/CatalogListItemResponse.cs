namespace Catalog.Core.DTOs.Catalog
{
    public class CatalogListItemResponse
    {
        #region Properties
        public int CatalogId { get; set; }

        public string CatalogCode { get; set; } = string.Empty;

        public string CustomerName { get; set; } = string.Empty;

        public DateTime ValidFrom { get; set; }

        public DateTime ValidTill { get; set; }

        public bool IsSubmitted { get; set; }

        public string CatalogStatus { get; set; } = string.Empty;
        #endregion
    }
}