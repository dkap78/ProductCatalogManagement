namespace Catalog.Core.DTOs.Payment
{
    public class PaymentHistoryResponse
    {
        #region
        public int PaymentId { get; set; }

        public DateTime PaymentDate { get; set; }

        public decimal Amount { get; set; }

        public string CurrencyCode { get; set; } = string.Empty;

        public string PaymentMode { get; set; } = string.Empty;

        public bool IsTokenPayment { get; set; }

        public string? Notes { get; set; }
        #endregion
    }
}