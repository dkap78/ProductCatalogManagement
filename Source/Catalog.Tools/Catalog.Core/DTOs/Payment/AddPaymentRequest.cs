namespace Catalog.Core.DTOs.Payment
{
    public class AddPaymentRequest
    {
        #region Properties
        public int CatalogId { get; set; }

        public DateTime PaymentDate { get; set; }

        public decimal Amount { get; set; }

        public string CurrencyCode { get; set; }

        public int PaymentModeId { get; set; }

        public bool IsTokenPayment { get; set; }

        public string Notes { get; set; }
        #endregion
    }
}