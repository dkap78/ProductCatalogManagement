using Catalog.Tools.Catalog.Core.DTOs.Authentication;

namespace Catalog.Data.Repositories.Interface
{
    public interface IAdminUserRepository
    {
        Task<AdminUser?> GetByEmailAsync(string email);

        Task<AdminUser?> GetByIdAsync(int userId);

        Task UpdatePasswordAsync(int userId, string passwordHash);
    }
}
