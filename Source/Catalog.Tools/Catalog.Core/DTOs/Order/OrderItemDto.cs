namespace Catalog.Core.DTOs.Order
{
    public class OrderItemDto
    {
        #region Properties
        public int CatalogSelectionId { get; set; }

        public int ProductId { get; set; }

        public int? VariantId { get; set; }

        public int Quantity { get; set; }

        public decimal SupplierPrice { get; set; }

        public string CurrencyCode { get; set; }
        #endregion
    }
}