namespace Catalog.Core.DTOs.Catalog
{
    public class CreateCatalogProductDto
    {
        #region Properties
        public int ProductId { get; set; }

        public int? VariantId { get; set; }

        public int DisplayOrder { get; set; }

        public string ProductNameSnapshot { get; set; } = string.Empty;

        public string VariantNameSnapshot { get; set; } = string.Empty;

        public decimal PriceSnapshot { get; set; }

        public string CurrencyCodeSnapshot { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        public string SummarySnapshot { get; set; } = string.Empty;
        #endregion
    }
}