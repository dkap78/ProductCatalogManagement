namespace Catalog.Core.DTOs.Catalog
{
    public class CatalogDetailResponse
    {
        #region Properties
        public int CatalogId { get; set; }

        public string CatalogCode { get; set; } = string.Empty;

        public string CustomerName { get; set; } = string.Empty;

        public DateTime ValidFrom{ get; set; }

        public DateTime ValidTill { get; set; }

        public bool IsSubmitted { get; set; }

        public bool IsExpired { get; set; }

        public List<CatalogProductResponse> Products { get; set; } = new();
        #endregion
    }
}