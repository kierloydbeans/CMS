using CMS.Application.DTOs.Authentication.Login;
using CMS.Application.Features.Clearance;
using CMS.Application.Interfaces;
using CMS.Application.Services;
using CMS.Application.Services.CMS.Application.Services;
using CMS.Domain.Interfaces;
using CMS.Infrastructure.Authentication;
using CMS.Infrastructure.Data;
using CMS.Infrastructure.Repositories; 
using CMS.Infrastructure.Security;      
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Views/StudentLogin";
        options.AccessDeniedPath = "/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAdminRepository, AdminRepository>();
builder.Services.AddScoped<IFacultyRepository, FacultyRepository>();
builder.Services.AddScoped<IClearanceApplicationRepository, ClearanceApplicationRepository>();
builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddScoped<ITokenService, TokenService>(); 
builder.Services.AddScoped<IFacultyLoginService, FacultyLoginService>();
builder.Services.AddScoped<IFacultyClearanceService, FacultyClearanceService>();
builder.Services.AddScoped<ISubmitClearanceApplicationService, SubmitClearanceApplicationService>();
builder.Services.AddScoped<IAdminLoginService, AdminLoginService>();
builder.Services.AddScoped<IAdminAccountService, AdminAccountService>();

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.Run();
