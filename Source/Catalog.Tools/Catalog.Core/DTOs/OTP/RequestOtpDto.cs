namespace Catalog.Core.DTOs.OTP
{
    public class RequestOtpDto
    {
        #region Properties
        public int CatalogId { get; set; }

        public string Email { get; set; }
        #endregion
    }
}
