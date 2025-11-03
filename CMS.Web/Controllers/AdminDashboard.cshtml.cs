using CMS.Application.DTOs.Admin;
using CMS.Application.DTOs.Authentication.Login;
using CMS.Application.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using CMS.Domain.Interfaces;
using CMS.Infrastructure.Security;


[Authorize(Roles = "Admin")] // ensures only logged-in admins can access
public class AdminDashboardModel : PageModel
{
    private readonly IAdminAccountService _adminService;
    private readonly ILogger<AdminDashboardModel> _logger;
    private readonly IPasswordHasher _passwordHasher;

    public AdminDashboardModel(IAdminAccountService adminService, ILogger<AdminDashboardModel> logger, IPasswordHasher passwordHasher)
    {
        _adminService = adminService;
        _logger = logger;
        _passwordHasher = passwordHasher;
    }

    // properties for view
    [BindProperty]
    public NewAccountDto NewAccount { get; set; } = new NewAccountDto();

    public List<AccountSummaryDto> Accounts { get; set; } = new List<AccountSummaryDto>();

    public string AdminFullName { get; set; } = "Administrator";

    public async Task OnGetAsync()
    {
        AdminFullName = User.FindFirstValue("FullName") ?? User.FindFirstValue(ClaimTypes.Name) ?? "Administrator";

        Accounts = await _adminService.GetAllAccountsAsync();
    }

    //adding a new account
    public async Task<IActionResult> OnPostAddAccountAsync()
    {
        if (!ModelState.IsValid)
        {
            await OnGetAsync(); 
            return Page();
        }

        string hashedPassword = _passwordHasher.HashPassword(NewAccount.Password);
        NewAccount.Password = hashedPassword;
        var accountId = await _adminService.CreateAccountAsync (NewAccount);

        try
        {
            await _adminService.CreateAccountAsync(NewAccount);
            TempData["SuccessMessage"] = $"Account '{NewAccount.Username}' created successfully.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating account.");
            TempData["ErrorMessage"] = "Error creating account. Ensure username is unique and department is valid.";
        }

        return RedirectToPage(); 
    }

    // deactivating/activating an account
    public async Task<IActionResult> OnPostUpdateStatusAsync(int userId, bool newStatus)
    {
        try
        {
            await _adminService.UpdateAccountStatusAsync(userId, newStatus);
            TempData["InfoMessage"] = $"Account ID {userId} status updated to {(newStatus ? "Active" : "Inactive")}.";
        }
        catch (KeyNotFoundException)
        {
            TempData["ErrorMessage"] = "User not found.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating account status.");
            TempData["ErrorMessage"] = "Error updating status.";
        }

        return RedirectToPage();
    }

    //logout
    public async Task<IActionResult> OnPostLogout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToPage("/AdminLogin");
    }
}