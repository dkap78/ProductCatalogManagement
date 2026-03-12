namespace Catalog.Core.DTOs.Authentication
{
    public class LoginRequest
    {
        #region Properties
        public string Email { get; set; }

        public string Password { get; set; }
        #endregion
    }
}
