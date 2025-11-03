using CMS.Domain.Entities;
using CMS.Domain.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using System.Threading.Tasks;

namespace CMS.Web.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentDashboardModel : PageModel
    {
        private readonly IClearanceApplicationRepository _applicationRepository;
        private readonly ILogger<StudentDashboardModel> _logger;

        public ClearanceApplication? StudentApplication { get; set; }

        public string StudentFullName { get; set; } = "Student";

        public StudentDashboardModel(IClearanceApplicationRepository applicationRepository, ILogger<StudentDashboardModel> logger)
        {
            _applicationRepository = applicationRepository;
            _logger = logger;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var studentNumber = User.FindFirstValue(ClaimTypes.Name);

            if (string.IsNullOrEmpty(studentNumber))
            {
                _logger.LogError("StudentNumber claim is missing for logged-in user.");
                
                return RedirectToPage("/StudentLogin");
            }

            var studentFirstName = User.FindFirstValue(ClaimTypes.GivenName) ?? User.FindFirstValue(ClaimTypes.Name) ?? "Student";
            StudentFullName = studentFirstName;

            StudentApplication = await _applicationRepository.GetByStudentNumberAsync(studentNumber);

            if (StudentApplication == null)
            {
                TempData["InfoMessage"] = "You have not submitted a clearance application yet. Please fill out the form below.";
                return Page();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostLogoutAsync()
        {
            await HttpContext.SignOutAsync(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme);
            _logger.LogInformation("Student logged out.");
            return RedirectToPage("/Index");
        }
    }
}