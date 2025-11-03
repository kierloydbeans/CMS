using System.ComponentModel.DataAnnotations;
using System; 

namespace CMS.Application.DTOs.ClearanceApplications
{
    public class SubmitClearanceApplicationCommand
    {

        [Required]
        public string LastName { get; set; }
        
        [Required]
        public string FirstName { get; set; }
        
        public string Mi { get; set; } 
        
        [Required]
        [Phone(ErrorMessage = "Please enter a valid contact number.")]
        public string ContactNumber { get; set; }
        
        [Required]
        [DataType(DataType.Date)]
        public DateTime Birthday { get; set; } 
        
        [Required]
        public string Sex { get; set; }
        
        [Required]
        public string StudentNumber { get; set; }
        
        [Required]
        public string Department { get; set; }
        
        [Required]
        public string Course { get; set; }
        
        [Required]
        public string YearLevel { get; set; }
        
        [Required]
        public string Section { get; set; }
        
        [Required]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string EmailAddress { get; set; }
        
        [Required]
        public string PurposeOfClearance { get; set; }
        
        public DateTime SubmissionDate { get; set; } 
    }
}
