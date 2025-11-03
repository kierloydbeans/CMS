using CMS.Application.DTOs.Authentication.Login;
using CMS.Domain.Entities;
using CMS.Infrastructure.Authentication; // Assuming ITokenService is here
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace CMS.Web.Controllers
{
    public class FacultyLoginModel : PageModel
    {
        private readonly ILogger<FacultyLoginModel> _logger;
        private readonly IFacultyLoginService _facultyLoginService;
        private readonly ITokenService _tokenService;

        [BindProperty]
        public LoginCommand Command { get; set; } = new LoginCommand();

        public FacultyLoginModel(ILogger<FacultyLoginModel> logger, IFacultyLoginService facultyLoginService, ITokenService tokenService)
        {
            _logger = logger;
            _facultyLoginService = facultyLoginService;
            _tokenService = tokenService;
        }

        public void OnGet()
        {
            ModelState.Clear();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var faculty = await _facultyLoginService.AuthenticateAsync(Command.Username, Command.Password);

            if (faculty == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid Account or Password for Faculty.");
                return Page();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, faculty.Id.ToString()),
                new Claim(ClaimTypes.Name, faculty.Username), 
                new Claim(ClaimTypes.Role, "Faculty"),
                new Claim("Department", faculty.Department ?? string.Empty)
            };

            var claimsIdentity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            _logger.LogInformation($"Faculty {faculty.Username} logged in successfully.");

            return RedirectToPage("/FacultyDashboard");
        }
    }
}