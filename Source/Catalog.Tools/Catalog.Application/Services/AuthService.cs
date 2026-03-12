using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Catalog.Application.Services.Interfaces;
using Catalog.Core.DTOs.Authentication;
using Catalog.Data.Repositories.Interface;
using Catalog.Infrastructure.Security;
using Catalog.Tools.Catalog.Core.DTOs.Authentication;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Catalog.Application.Services
{
    public class AuthService : IAuthService
    {
        #region Variables
        private readonly IAdminUserRepository _repository;
        private readonly IConfiguration _config;
        #endregion

        #region Constructor
        public AuthService(IAdminUserRepository repository, IConfiguration config)
        {
            _repository = repository;
            _config = config;
        }
        #endregion

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var user = await _repository.GetByEmailAsync(request.Email);

            if (user == null)
                throw new Exception("Invalid login");

            if (!PasswordHasher.VerifyPassword(request.Password, user.PasswordHash))
                throw new Exception("Invalid login");

            var token = GenerateToken(user);

            return new LoginResponse
            {
                Token = token,
                Expiration = DateTime.UtcNow.AddHours(8),
                Email = user.Email,
                FullName = user.FullName
            };
        }

        public async Task ChangePasswordAsync(int userId, ChangePasswordRequest request)
        {
            var user = await _repository.GetByIdAsync(userId);

            if (user == null)
                throw new Exception("User not found");

            if (!PasswordHasher.VerifyPassword(request.CurrentPassword, user.PasswordHash))
                throw new Exception("Current password incorrect");

            if (request.NewPassword.Length < 8)
                throw new Exception("Password must be at least 8 characters");

            var newHash = PasswordHasher.HashPassword(request.NewPassword);

            await _repository.UpdatePasswordAsync(
                userId,
                newHash);
        }

        private string GenerateToken(AdminUser user)
        {
            var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Key"]));

            var creds = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.AdminUserId.ToString()),
                new Claim(ClaimTypes.Email, user.Email)
            };

            var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
