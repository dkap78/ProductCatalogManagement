namespace Catalog.Core.DTOs.Catalog
{
    public class CatalogProductResponse
    {
        #region Properties
        public int CatalogProductId { get; set; }

        public int ProductId { get; set; }

        public int? VariantId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string VariantName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string CurrencyCode { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        public string Summary { get; set; } = string.Empty;
        #endregion
    }
}