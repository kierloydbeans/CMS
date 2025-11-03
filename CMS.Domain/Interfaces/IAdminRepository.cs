using CMS.Domain.Entities;
using System.Threading.Tasks;

namespace CMS.Domain.Interfaces
{
    public interface IAdminRepository
    {
        Task<Admin?> GetByUsernameAsync(string username);
        Task<Admin?> GetByIdAsync(int adminId);
        Task UpdateAsync(Admin admin);
        Task AddAsync(Admin admin);
        Task<int> SaveChangesAsync();
    }
}