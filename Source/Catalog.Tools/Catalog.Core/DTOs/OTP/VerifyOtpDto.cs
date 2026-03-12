namespace Catalog.Core.DTOs.OTP
{
    public class VerifyOtpDto
    {
        #region Properties
        public int CatalogId { get; set; }

        public string Email { get; set; }

        public string OTP { get; set; }
        #endregion
    }
}
