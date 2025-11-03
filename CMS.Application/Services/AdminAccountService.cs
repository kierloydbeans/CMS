using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS.Application.Interfaces;
using CMS.Application.DTOs.Admin;
using CMS.Domain.Interfaces;

namespace CMS.Application.Services
{
    namespace CMS.Application.Services
    {
        public class AdminAccountService : IAdminAccountService
        {
            private readonly IAdminRepository _adminRepository;
            private readonly IFacultyRepository _facultyRepository;
            private readonly IUserRepository _userRepository;


            // Inject repositories here if needed, e.g., IAccountRepository _accountRepository;
            public AdminAccountService(IAdminRepository adminRepository, IFacultyRepository facultyRepository, IUserRepository userRepository)
            {
                _adminRepository = adminRepository;
                _facultyRepository = facultyRepository;
                _userRepository = userRepository;
            }

            public Task<int> CreateAccountAsync(NewAccountDto accountDto)
            {
                // TODO: Implement actual logic to save the new account
                return Task.FromResult(1); // Placeholder return
            }

            public async Task<List<AccountSummaryDto>> GetAllAccountsAsync()
            {
                var allAccounts = new List<AccountSummaryDto>();
                //fetch admin
                var admins = await _adminRepository.GetAllAsync();
                allAccounts.AddRange(admins.Select(a => new AccountSummaryDto
                {
                    Id = a.Id,
                    Username = a.Username,
                    FullName = $"{a.FirstName} {a.LastName}",
                    Role = "Admin",
                    IsActive = true
                }));

                //fetch students
                var users = await _userRepository.GetAllAsync();
                allAccounts.AddRange(users.Select(u => new AccountSummaryDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    FullName = $"{u.FirstName} {u.LastName}",
                    Role = u.Role, // Assuming User entity has a Role property ("Student")
                    IsActive = u.IsActive
                }));

                //fetch faculty
                var faculty = await _facultyRepository.GetAllAsync();
                allAccounts.AddRange(faculty.Select(f => new AccountSummaryDto
                {
                    Id = f.Id,
                    Username = f.Username,
                    FullName = $"{f.FirstName} {f.LastName}",
                    Role = "Faculty", // Explicitly set role
                    IsActive = f.IsActive
                }));

                return allAccounts.OrderBy(a => a.Username).ToList();
            }

            public Task UpdateAccountStatusAsync(int userId, bool isActive)
            {
                // TODO: Implement actual logic to update status
                return Task.CompletedTask;
            }
        }
    }
}