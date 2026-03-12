namespace Catalog.Core.Entities
{
    public class CatalogOrder
    {
        #region Properties
        public int OrderId { get; set; }

        public int CatalogId { get; set; }

        public string OrderNumber { get; set; } = string.Empty;

        public int SupplierId { get; set; }

        public DateTime OrderDate { get; set; }

        public string CurrencyCode { get; set; } = string.Empty;

        public decimal TotalAmount { get; set; }

        public string OrderStatus { get; set; } = string.Empty;

        public string? Notes { get; set; }

        public DateTime CreatedOn { get; set; }
        #endregion
    }
}