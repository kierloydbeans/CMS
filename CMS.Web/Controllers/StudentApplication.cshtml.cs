using CMS.Application.DTOs.ClearanceApplications;
using CMS.Application.Features.Clearance;
using CMS.Domain.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using System.Threading.Tasks;

namespace CMS.Web.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentApplicationModel : PageModel
    {
        private readonly ISubmitClearanceApplicationService _submitService;
        private readonly IClearanceApplicationRepository _readRepository; 
        private readonly ILogger<StudentApplicationModel> _logger;

        [BindProperty]
        public SubmitClearanceApplicationCommand Command { get; set; } = new SubmitClearanceApplicationCommand();

        [TempData]
        public string ?StatusMessage { get; set; } 

        public StudentApplicationModel(
            ISubmitClearanceApplicationService submitService,
            IClearanceApplicationRepository readRepository,
            ILogger<StudentApplicationModel> logger)
        {
            _submitService = submitService;
            _readRepository = readRepository;
            _logger = logger;
        }

        public async Task OnGetAsync()
        {
            var studentNumber = User.FindFirstValue(ClaimTypes.Name);

            if (string.IsNullOrEmpty(studentNumber))
            {
                _logger.LogError("StudentNumber claim is missing for logged-in user.");
                return;
            }

            var existingApplication = await _readRepository.GetByStudentNumberAsync(studentNumber);

            if (existingApplication != null)
            {
                Command = new SubmitClearanceApplicationCommand
                {
                    LastName = existingApplication.LastName,
                    FirstName = existingApplication.FirstName,
                    Mi = existingApplication.Mi,
                    ContactNumber = existingApplication.ContactNumber,
                    Birthday = existingApplication.Birthday,
                    Sex = existingApplication.Sex,
                    StudentNumber = existingApplication.StudentNumber,
                    Department = existingApplication.Department,
                    Course = existingApplication.Course,
                    YearLevel = existingApplication.YearLevel,
                    Section = existingApplication.Section,
                    EmailAddress = existingApplication.EmailAddress,
                    PurposeOfClearance = existingApplication.PurposeOfClearance
                };
            }
            else
            {
                Command.StudentNumber = studentNumber;
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                StatusMessage = "Error: Please check the form for errors and try again.";
                return Page();
            }
            try
            {
                Command.SubmissionDate = DateTime.UtcNow;

                await _submitService.SubmitAsync(Command);

                StatusMessage = "Application submitted successfully! Check your dashboard for status updates.";

                return RedirectToPage("/StudentDashboard");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                StatusMessage = $"Error: {ex.Message}";
                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting clearance application for student {StudentNumber}", Command.StudentNumber);
                ModelState.AddModelError(string.Empty, "An unexpected error occurred during submission.");
                StatusMessage = "Error: An unexpected error occurred. Please try again later.";
                return Page();
            }
        }
        public async Task<IActionResult> OnPostLogoutAsync()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            _logger.LogInformation("Student logged out.");
            return RedirectToPage("/Index"); 
        }
    }
}