using CMS.Domain.Entities;
using CMS.Domain.Interfaces;
using CMS.Infrastructure.Data; 
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace CMS.Infrastructure.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly ApplicationDbContext _context;

        public AdminRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Admin?> GetByUsernameAsync(string username)
        {
            return await _context.Admins
                                 .AsNoTracking()
                                 .FirstOrDefaultAsync(a => a.Username == username);
        }

        public async Task<Admin?> GetByIdAsync(int adminId)
        {
            return await _context.Admins.FindAsync(adminId);
        }

        public async Task UpdateAsync(Admin admin)
        {
            _context.Admins.Update(admin);
           
        }

        public async Task AddAsync(Admin admin)
        {
            await _context.Admins.AddAsync(admin);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Admin>> GetAllAsync()
        {
            return await _context.Admins
                                 .AsNoTracking()
                                 .ToListAsync();
        }
    }
}