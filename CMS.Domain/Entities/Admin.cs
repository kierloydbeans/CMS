using System.ComponentModel.DataAnnotations;

namespace CMS.Domain.Entities
{
    public class Admin
    {
        public int Id { get; set; }

        [Required]
        public string Username { get; set; } 

        [Required]
        public string HashedPassword { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        public bool IsActive { get; set; } = true; 
    }
}