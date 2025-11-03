using CMS.Application.DTOs.ClearanceApplications;
using CMS.Domain.Entities;
using CMS.Domain.Interfaces;
using System;
using System.Threading.Tasks;

namespace CMS.Application.Features.Clearance
{
    public class SubmitClearanceApplicationService : ISubmitClearanceApplicationService
    {
        private readonly IClearanceApplicationRepository _repository;
        public SubmitClearanceApplicationService(IClearanceApplicationRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> SubmitAsync(SubmitClearanceApplicationCommand command)
        {
            var newApplication = new ClearanceApplication
            {
                LastName = command.LastName,
                FirstName = command.FirstName,
                Mi = command.Mi,
                ContactNumber = command.ContactNumber,
                Birthday = command.Birthday,
                Sex = command.Sex,
                StudentNumber = command.StudentNumber,
                Department = command.Department,
                Course = command.Course,
                YearLevel = command.YearLevel,
                Section = command.Section,
                EmailAddress = command.EmailAddress,
                PurposeOfClearance = command.PurposeOfClearance,
                SubmissionDate = DateTime.UtcNow,

                LibraryStatus = "Pending",
                AccountingStatus = "Pending",
                LaboratoryStatus = "Pending", 
                RegistrarStatus = "Pending",  
                OverallClearanceStatus = "Pending"
            };

            await _repository.AddAsync(newApplication);
            await _repository.SaveChangesAsync();

            return newApplication.Id;
        }
    }
}
