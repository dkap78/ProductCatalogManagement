namespace Catalog.Core.DTOs.Authentication
{
    public class LoginResponse
    {
        #region Properties
        public string Token { get; set; }

        public DateTime Expiration { get; set; }

        public string Email { get; set; }

        public string FullName { get; set; }
        #endregion
    }
}
