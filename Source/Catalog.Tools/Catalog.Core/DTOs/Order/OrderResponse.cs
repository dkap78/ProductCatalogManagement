namespace Catalog.Core.DTOs.Order
{
    public class OrderResponse
    {
        #region Properties
        public int OrderId { get; set; }

        public string OrderNumber { get; set; } = string.Empty;

        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }

        public string CurrencyCode { get; set; } = string.Empty;

        public string OrderStatus { get; set; } = string.Empty;

        public List<OrderItemDto> Items { get; set; } = new();
        #endregion
    }
}