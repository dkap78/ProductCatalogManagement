namespace Catalog.Core.DTOs.Payment
{
    public class PaymentResponse
    {
        #region Properties
        public int PaymentId { get; set; }

        public DateTime PaymentDate { get; set; }

        public decimal Amount { get; set; }

        public string CurrencyCode { get; set; }

        public string PaymentMode { get; set; }
        #endregion
    }
}