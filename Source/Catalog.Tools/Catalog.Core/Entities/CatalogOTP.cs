namespace Catalog.Core.Entities
{
    public class CatalogOTP
    {
        #region Propreties
        public int OTPId { get; set; }

        public int CatalogId { get; set; }

        public string Email { get; set; } = string.Empty;

        public string OTPCode { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; }

        public DateTime ExpiryTime { get; set; }

        public bool IsUsed { get; set; }
        #endregion
    }
}