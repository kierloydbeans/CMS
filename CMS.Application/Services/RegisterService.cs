using CMS.Domain.Entities;
using CMS.Domain.Interfaces; 
using System.Threading.Tasks;
using CMS.Application.DTOs.Authentication.Registration;

namespace CMS.Application.Services 
{
    public class RegisterService : IRegisterService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public RegisterService(IUserRepository userRepository, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<bool> RegisterAsync(string username, string password, string firstName, string lastName)
        {
            if (await _userRepository.ExistsByUsernameAsync(username))
            {
                return false;
            }

            var hashedPassword = _passwordHasher.HashPassword(password);
            
            var newUser = new User
            {
                Username = username,
                HashedPassword = hashedPassword,
                FirstName = firstName,
                LastName = lastName
            };

            await _userRepository.AddAsync(newUser);
            await _userRepository.SaveChangesAsync();

            return true;
        }
    }
}