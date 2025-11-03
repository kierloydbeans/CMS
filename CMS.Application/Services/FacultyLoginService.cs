using CMS.Domain.Entities;
using CMS.Domain.Interfaces; 
using System.Threading.Tasks;
using CMS.Application.DTOs.Authentication.Login; 


namespace CMS.Application.Services
{
    public class FacultyLoginService : IFacultyLoginService
    {
        //inject domain repo
        private readonly IFacultyRepository _facultyRepository;
        private readonly IPasswordHasher _passwordHasher;

        public FacultyLoginService(IFacultyRepository facultyRepository, IPasswordHasher passwordHasher)
        {
            _facultyRepository = facultyRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<Faculty?> AuthenticateAsync(string username, string password)
        {
            // call repo to get username
            var faculty = await _facultyRepository.GetByUsernameAsync(username);

            if (faculty == null || !_passwordHasher.VerifyPassword(password, faculty.HashedPassword))
            {
                return null;
            }

            // return domain entity
            return faculty;
        }
    }
}