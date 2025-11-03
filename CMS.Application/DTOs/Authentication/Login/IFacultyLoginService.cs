using CMS.Domain.Entities;
using System.Threading.Tasks;

namespace CMS.Application.DTOs.Authentication.Login
{
    public interface IFacultyLoginService
    {
        Task<Faculty?> AuthenticateAsync(string username, string password);
    }
}