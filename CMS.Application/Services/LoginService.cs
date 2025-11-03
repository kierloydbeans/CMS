using CMS.Domain.Entities;
using CMS.Domain.Interfaces;
using System.Threading.Tasks;
using CMS.Application.DTOs.Authentication.Login; 

namespace CMS.Application.Services 
{
    public class LoginService : ILoginService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public LoginService(IUserRepository userRepository, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<User> AuthenticateAsync(string username, string password)
        {
            var user = await _userRepository.GetByUsernameAsync(username);

            if (user == null || !_passwordHasher.VerifyPassword(password, user.HashedPassword))
            {
                return null;
            }

            // return domain entity
            return user;
        }
    }
}