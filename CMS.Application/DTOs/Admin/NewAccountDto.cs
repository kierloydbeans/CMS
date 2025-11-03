using System.ComponentModel.DataAnnotations;

namespace CMS.Application.DTOs.Admin
{
    public class NewAccountDto
    {
        [Required(ErrorMessage = "Username/ID is required.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "First Name is required.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last Name is required.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role must be selected.")]
        public string Role { get; set; } = string.Empty; // "Student" or "Faculty"

        // Nullable property, only required if Role is 'Faculty'
        public string? Department { get; set; }
    }
}