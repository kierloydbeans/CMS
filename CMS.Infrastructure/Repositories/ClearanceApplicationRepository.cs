using CMS.Domain.Entities;
using CMS.Domain.Interfaces;
using CMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic; 
using System.Linq;               
using System.Threading.Tasks;

namespace CMS.Infrastructure.Repositories
{
    public class ClearanceApplicationRepository : IClearanceApplicationRepository
    {
        private readonly ApplicationDbContext _context;

        public ClearanceApplicationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(ClearanceApplication application)
        {
            await _context.ClearanceApplications.AddAsync(application);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task<ClearanceApplication?> GetByStudentNumberAsync(string studentNumber)
        {
            return await _context.ClearanceApplications
                                 .FirstOrDefaultAsync(a => a.StudentNumber == studentNumber);
        }

        public async Task<ClearanceApplication?> GetApplicationByIdAsync(int applicationId)
        {
            return await _context.ClearanceApplications
                                 .FirstOrDefaultAsync(a => a.Id == applicationId);
        }

        public async Task<List<ClearanceApplication>> GetApplicationsByDepartmentAsync(string departmentName)
        {
            return await _context.ClearanceApplications
                                 .Where(a => a.OverallClearanceStatus == "Pending" || a.OverallClearanceStatus == "In Progress")
                                 .ToListAsync();
        }
    }
}