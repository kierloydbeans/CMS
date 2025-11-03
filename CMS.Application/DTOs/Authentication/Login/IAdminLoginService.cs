using CMS.Domain.Entities;
using System.Threading.Tasks;

namespace CMS.Application.DTOs.Authentication.Login
{
    public interface IAdminLoginService
    {
        // Authenticate and return the User object on success, or null.
        Task<CMS.Domain.Entities.Admin?> AuthenticateAsync(string username, string password);
    }
}