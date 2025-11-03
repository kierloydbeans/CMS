namespace CMS.Application.DTOs.Admin
{
    public class AccountSummaryDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // "Student" or "Faculty"
        public bool IsActive { get; set; }
    }
}