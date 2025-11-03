using CMS.Application.DTOs.ClearanceApplications;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS.Application.Interfaces
{
    public interface IFacultyClearanceService
    {
        // get all applications by dept
        Task<List<StudentApplicationSummaryDto>> GetDepartmentApplicationsAsync(string departmentName);

        // update application
        Task UpdateClearanceStatusAsync(UpdateClearanceStatusCommand command);
    }
}