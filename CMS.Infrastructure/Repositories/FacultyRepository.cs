using CMS.Domain.Entities;
using CMS.Domain.Interfaces;
using CMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;


namespace CMS.Infrastructure.Repositories
{
    public class FacultyRepository : IFacultyRepository
    {
        private readonly ApplicationDbContext _context; 

        public FacultyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Faculty?> GetByUsernameAsync(string username)
        {
            return await _context.Faculties
                .AsNoTracking()
                
                .FirstOrDefaultAsync(f => f.Username == username);
        }

        public async Task<IEnumerable<Faculty>> GetAllAsync()
        {
            return await _context.Faculties
                                 .AsNoTracking()
                                 .ToListAsync();
        }
    }
}