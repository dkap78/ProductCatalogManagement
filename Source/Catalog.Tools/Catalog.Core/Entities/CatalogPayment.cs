namespace Catalog.Core.Entities
{
    public class CatalogPayment
    {
        #region Properties
        public int PaymentId { get; set; }

        public int CatalogId { get; set; }

        public DateTime PaymentDate { get; set; }

        public decimal Amount { get; set; }

        public string CurrencyCode { get; set; } = string.Empty;

        public int PaymentModeId { get; set; }

        public bool IsTokenPayment { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedOn { get; set; }
        #endregion
    }
}