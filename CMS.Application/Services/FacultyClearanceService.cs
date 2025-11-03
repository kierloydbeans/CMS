using CMS.Application.DTOs.ClearanceApplications;
using CMS.Application.Interfaces;
using CMS.Domain.Entities;
using CMS.Domain.Interfaces;
using System.Collections.Generic;
using System.Reflection; 
using System.Threading.Tasks;


namespace CMS.Application.Services
{
    public class FacultyClearanceService : IFacultyClearanceService
    {
        private readonly IClearanceApplicationRepository _applicationRepository;
        private readonly IUserRepository _userRepository; 

        public FacultyClearanceService(IClearanceApplicationRepository applicationRepository, IUserRepository userRepository)
        {
            _applicationRepository = applicationRepository;
            _userRepository = userRepository;
        }

        public async Task<List<StudentApplicationSummaryDto>> GetDepartmentApplicationsAsync(string departmentName)
        {
            var applications = await _applicationRepository.GetApplicationsByDepartmentAsync(departmentName);
            var dtos = new List<StudentApplicationSummaryDto>();

            string statusPropertyName = $"{departmentName}Status";
            PropertyInfo? statusProp = typeof(ClearanceApplication).GetProperty(statusPropertyName);

            foreach (var app in applications)
            {
                var student = await _userRepository.GetByUsernameAsync(app.FirstName);
                string currentStatus = statusProp?.GetValue(app)?.ToString() ?? "Pending";

                dtos.Add(new StudentApplicationSummaryDto
                {
                    ApplicationId = app.Id,
                    StudentFullName = student != null ? $"{student.FirstName} {student.LastName}" : "Unknown Student",
                    DateSubmitted = app.SubmissionDate,
                    Status = currentStatus
                });
            }

            return dtos;
        }

        public async Task UpdateClearanceStatusAsync(UpdateClearanceStatusCommand command)
        {
            var application = await _applicationRepository.GetApplicationByIdAsync(command.ApplicationId);

            if (application == null)
            {
                throw new KeyNotFoundException($"Application with ID {command.ApplicationId} not found.");
            }
            string statusPropertyName = $"{command.Department}Status"; 
            PropertyInfo? statusProp = typeof(ClearanceApplication).GetProperty(statusPropertyName);

            if (statusProp != null && statusProp.PropertyType == typeof(string))
            {
                statusProp.SetValue(application, command.Status);

                await _applicationRepository.SaveChangesAsync();
            }
            else
            {
                throw new InvalidOperationException($"Invalid department name or property not found: {statusPropertyName}");
            }
        }
    }
}