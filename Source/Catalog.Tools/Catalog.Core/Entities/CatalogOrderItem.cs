namespace Catalog.Core.Entities
{
    public class CatalogOrderItem
    {
        #region Properties
        public int OrderItemId { get; set; }

        public int OrderId { get; set; }

        public int CatalogSelectionId { get; set; }

        public int ProductId { get; set; }

        public int? VariantId { get; set; }

        public string ProductNameSnapshot { get; set; } = string.Empty;

        public string VariantNameSnapshot { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal SupplierPrice { get; set; }

        public string CurrencyCode { get; set; } = string.Empty;

        public decimal LineTotal { get; set; }
        #endregion
    }
}