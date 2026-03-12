namespace Catalog.Tools.Catalog.Core.DTOs.Authentication
{
    public class AdminUser
    {
        #region Properties
        public int AdminUserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = false;
        public DateTime CreatedOn { get; set; } = new DateTime();
        #endregion
    }
}
