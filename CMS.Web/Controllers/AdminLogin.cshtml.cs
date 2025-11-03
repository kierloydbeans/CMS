using CMS.Application.DTOs.Authentication.Login;
using CMS.Domain.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;

namespace CMS.Web.Controllers
{
    public class AdminLoginModel : PageModel
    {
        private readonly IAdminLoginService _adminLoginService;
        private readonly ILogger<AdminLoginModel> _logger;

        [BindProperty]
        public LoginCommand Command { get; set; } = new LoginCommand();

        public AdminLoginModel(IAdminLoginService adminLoginService, ILogger<AdminLoginModel> logger)
        {
            _adminLoginService = adminLoginService;
            _logger = logger;
        }

        public IActionResult OnGet()
        {
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Admin"))
            {
                return RedirectToPage("/AdminDashboard");
            }

            ModelState.Clear();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var adminUser = await _adminLoginService.AuthenticateAsync(Command.Username, Command.Password);

            if (adminUser == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid Admin Credentials.");
                return Page();
            }


            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, adminUser.Id.ToString()),
                new Claim(ClaimTypes.Name, adminUser.Username),
                new Claim(ClaimTypes.Role, "Admin"),
                new Claim("FullName", $"{adminUser.FirstName} {adminUser.LastName}")
            };

            var claimsIdentity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));

            _logger.LogInformation($"Admin {adminUser.Username} logged in successfully.");
            return RedirectToPage("/AdminDashboard");
        }
    }
}