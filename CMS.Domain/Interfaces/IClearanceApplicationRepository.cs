using CMS.Domain.Entities;
using System.Threading.Tasks;

namespace CMS.Domain.Interfaces
{
    public interface IClearanceApplicationRepository
    {
        Task AddAsync(ClearanceApplication application);

        Task<int> SaveChangesAsync();

        Task<ClearanceApplication?> GetByStudentNumberAsync(string studentNumber);

        Task<List<ClearanceApplication>> GetApplicationsByDepartmentAsync(string departmentName);

        Task<ClearanceApplication?> GetApplicationByIdAsync(int applicationId);

        //Task<int> SaveChangesAsync();
    }
}
