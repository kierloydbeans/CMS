using CMS.Domain.Entities;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace CMS.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<User> GetByUsernameAsync(string username);
        Task<bool> ExistsByUsernameAsync(string username);
        Task AddAsync(User user);
        Task<int> SaveChangesAsync();
    }
}