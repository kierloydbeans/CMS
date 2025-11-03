using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string HashedPassword { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        [Required]
        public string StudentNumber { get; set; }

        public virtual ICollection<ClearanceApplication> ClearanceApplications { get; set; } = new List<ClearanceApplication>();
    }
}
