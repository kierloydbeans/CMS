using CMS.Application.DTOs.Authentication.Login;
using CMS.Domain.Entities; 
using CMS.Domain.Interfaces;
using System.Threading.Tasks;

namespace CMS.Application.Services
{
    public class AdminLoginService : IAdminLoginService
    {
        // inject admin repo
        private readonly IAdminRepository _adminRepository;
        private readonly IPasswordHasher _passwordHasher;

        public AdminLoginService(IAdminRepository adminRepository, IPasswordHasher passwordHasher)
        {
            _adminRepository = adminRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<Admin?> AuthenticateAsync(string username, string password)
        {
            // find admin by username
            var adminUser = await _adminRepository.GetByUsernameAsync(username);

            if (adminUser == null)
            {
                return null;
            }

            if (!_passwordHasher.VerifyPassword(password, adminUser.HashedPassword))
            {
                return null;
            }

            // check if active
            if (!adminUser.IsActive)
            {
                return null;
            }

            return adminUser;
        }
    }
}