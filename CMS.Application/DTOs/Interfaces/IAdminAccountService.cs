// File: CMS.Application.Interfaces/IAdminAccountService.cs

using CMS.Application.DTOs.Admin;
using CMS.Application.DTOs.Authentication.Login;
using CMS.Domain.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS.Application.Interfaces
{
    public interface IAdminAccountService
    {

        Task<int> CreateAccountAsync(NewAccountDto accountDto);
        Task<List<AccountSummaryDto>> GetAllAccountsAsync();
        Task UpdateAccountStatusAsync(int userId, bool isActive);
    }
}