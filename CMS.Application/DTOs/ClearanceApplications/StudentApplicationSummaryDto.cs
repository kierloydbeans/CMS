using System;

namespace CMS.Application.DTOs.ClearanceApplications
{
    public class StudentApplicationSummaryDto
    {
        public int ApplicationId { get; set; }
        public string StudentFullName { get; set; }
        public DateTime DateSubmitted { get; set; }
        public string Status { get; set; } 
    }
}