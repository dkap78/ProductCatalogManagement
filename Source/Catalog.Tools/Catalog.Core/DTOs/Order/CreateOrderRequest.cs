namespace Catalog.Core.DTOs.Order
{
    public class CreateOrderRequest
    {
        #region Properties
        public int CatalogId { get; set; }

        public int SupplierId { get; set; }

        public string CurrencyCode { get; set; }

        public List<OrderItemDto> Items { get; set; }
        #endregion
    }
}