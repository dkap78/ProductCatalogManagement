namespace Catalog.Core.Entities
{
    public class CatalogProduct
    {
        #region Properties
        public int CatalogProductId { get; set; }

        public int CatalogId { get; set; }

        public int ProductId { get; set; }

        public int? VariantId { get; set; }

        public int DisplayOrder { get; set; }

        public string ProductNameSnapshot { get; set; } = string.Empty;

        public string VariantNameSnapshot { get; set; } = string.Empty;
        
        public string SupplierNameSnapshot { get; set; } = string.Empty;

        public decimal PriceSnapshot { get; set; }

        public string CurrencyCodeSnapshot { get; set; } = string.Empty;

        public string PrimaryImageUrl { get; set; } = string.Empty;

        public string? SummarySnapshot { get; set; }

        public DateTime CreatedOn { get; set; }
        #endregion
    }
}