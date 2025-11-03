using CMS.Application.DTOs.Authentication.Login;
using CMS.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace CMS.Web.Controllers
{
    public class StudentLoginModel : PageModel
    {
        private readonly ILogger<StudentLoginModel> _logger;
        private readonly ILoginService _loginService;
        private readonly ITokenService _tokenService;

        [BindProperty]
        public LoginCommand Command { get; set; } = new LoginCommand();

        public StudentLoginModel(ILogger<StudentLoginModel> logger, ILoginService loginService, ITokenService tokenService)
        {
            _logger = logger;
            _loginService = loginService;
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

            var user = await _loginService.AuthenticateAsync(Command.Username, Command.Password);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid Username or Password.");
                return Page();
            }

            var claims = new List<Claim>
{
    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), 
    
    new Claim(ClaimTypes.Name, user.Username), 
    
    new Claim(ClaimTypes.GivenName, user.FirstName), 
    
    new Claim(ClaimTypes.Role, "Student")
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

            _logger.LogInformation($"Student {user.Username} logged in successfully.");

            return RedirectToPage("/StudentDashboard");
        }
    }
}