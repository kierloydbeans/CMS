using CMS.Application.DTOs.ClearanceApplications;
using CMS.Application.Interfaces; // New Service Interface
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

// enforce that only Faculty can access this page
[Authorize(Roles = "Faculty")]
public class FacultyDashboardModel : PageModel
{
    private readonly IFacultyClearanceService _clearanceService;
    private readonly ILogger<FacultyDashboardModel> _logger;

    public FacultyDashboardModel(IFacultyClearanceService clearanceService, ILogger<FacultyDashboardModel> logger)
    {
        _clearanceService = clearanceService;
        _logger = logger;
    }

    [BindProperty(SupportsGet = true)]
    public string FacultyFullName { get; set; } = string.Empty;

    public List<StudentApplicationSummaryDto> Applications { get; set; } = new List<StudentApplicationSummaryDto>();

    private string FacultyDepartment { get; set; } = string.Empty;
    private int FacultyId { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var departmentClaim = User.FindFirstValue("Department"); 

        if (userIdClaim == null || departmentClaim == null || !int.TryParse(userIdClaim, out int facultyId))
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToPage("/Views/FacultyLogin");
        }

        FacultyId = facultyId;
        FacultyDepartment = departmentClaim;
        FacultyFullName = User.FindFirstValue(ClaimTypes.Name) ?? "Faculty Member";

        Applications = await _clearanceService.GetDepartmentApplicationsAsync(FacultyDepartment);

        return Page();
    }

    public async Task<IActionResult> OnPostLogout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToPage("FacultyLogin");
    }

    public async Task<IActionResult> OnPostApproveAsync(int applicationId)
    {
        var department = User.FindFirstValue("Department");

        if (department == null)
        {
            TempData["ErrorMessage"] = "Department claim is missing. Cannot process request.";
            return RedirectToPage();
        }

        var command = new UpdateClearanceStatusCommand
        {
            ApplicationId = applicationId,
            Department = department,
            Status = "Approved"
        };

        await _clearanceService.UpdateClearanceStatusAsync(command);

        TempData["InfoMessage"] = $"Application {applicationId} has been **Approved** for the {department} department.";
        _logger.LogInformation($"Faculty in {department} approved application {applicationId}.");

        return RedirectToPage(); 
    }

    public async Task<IActionResult> OnPostRejectAsync(int applicationId)
    {
        var department = User.FindFirstValue("Department");

        if (department == null)
        {
            TempData["ErrorMessage"] = "Department claim is missing. Cannot process request.";
            return RedirectToPage();
        }

        var command = new UpdateClearanceStatusCommand
        {
            ApplicationId = applicationId,
            Department = department,
            Status = "Rejected"
        };

        await _clearanceService.UpdateClearanceStatusAsync(command);

        TempData["InfoMessage"] = $"Application {applicationId} has been **Rejected** for the {department} department.";
        _logger.LogInformation($"Faculty in {department} rejected application {applicationId}.");

        return RedirectToPage(); 
    }
}